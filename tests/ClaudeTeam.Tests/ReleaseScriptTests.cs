using System.Diagnostics;

namespace ClaudeTeam.Tests;

// Runs scripts/release.cs as a process. The script finds its checkout from its own file path,
// so each test runs a copy of the script in a new Git repository.
public sealed class ReleaseScriptTests : IDisposable
{
    private const string UntrackedMessage = "The working tree has untracked files. Commit, delete, or ignore them first.";

    private const string UncommittedMessage = "The working tree has uncommitted changes. Commit or discard them first.";

    private static readonly TimeSpan ProcessLimit = TimeSpan.FromMinutes(3);

    // The names of the variables that tie Git to one repository, for example GIT_DIR.
    internal static readonly string[] RepositoryVariables = ReadRepositoryVariables();

    private readonly DirectoryInfo _root = Directory.CreateTempSubdirectory("claude-team-release-tests-");
    private readonly string _repository;
    private readonly string _script;
    private readonly string _gitConfig;

    public ReleaseScriptTests()
    {
        _repository = Directory.CreateDirectory(Path.Combine(_root.FullName, "repo")).FullName;
        _gitConfig = Path.Combine(_root.FullName, "gitconfig");
        File.WriteAllText(_gitConfig, "");

        var scripts = Directory.CreateDirectory(Path.Combine(_repository, "scripts")).FullName;
        _script = Path.Combine(scripts, "release.cs");
        File.Copy(Path.Combine(FindRepositoryRoot(), "scripts", "release.cs"), _script);
        File.WriteAllText(Path.Combine(_repository, "tracked.txt"), "first\n");

        Git("init", "--initial-branch=main");
        Git("add", ".");
        Git("commit", "-m", "initial");
    }

    public void Dispose()
    {
        // On Windows, Git makes its object files read-only, and Delete refuses a read-only file.
        foreach (var file in _root.EnumerateFiles("*", SearchOption.AllDirectories))
            file.Attributes = FileAttributes.Normal;
        _root.Delete(recursive: true);
    }

    [Fact]
    public void Tag_with_only_untracked_files_names_untracked_files()
    {
        AddUntrackedFile();

        var (exitCode, error) = RunTag();

        Assert.Contains(UntrackedMessage, error);
        Assert.DoesNotContain("uncommitted changes", error);
        Assert.Empty(Git("tag"));
        Assert.Equal(1, exitCode);
    }

    [Fact]
    public void Tag_with_only_tracked_changes_names_uncommitted_changes()
    {
        ChangeTrackedFile();

        var (exitCode, error) = RunTag();

        Assert.Contains(UncommittedMessage, error);
        Assert.DoesNotContain("untracked files", error);
        Assert.Empty(Git("tag"));
        Assert.Equal(1, exitCode);
    }

    [Fact]
    public void Tag_with_tracked_changes_and_untracked_files_names_uncommitted_changes()
    {
        ChangeTrackedFile();
        AddUntrackedFile();

        var (exitCode, error) = RunTag();

        Assert.Contains(UncommittedMessage, error);
        Assert.DoesNotContain("untracked files", error);
        Assert.Empty(Git("tag"));
        Assert.Equal(1, exitCode);
    }

    [Fact]
    public void Tag_with_only_staged_changes_names_uncommitted_changes()
    {
        ChangeTrackedFile();
        Git("add", "tracked.txt");

        var (exitCode, error) = RunTag();

        Assert.Contains(UncommittedMessage, error);
        Assert.DoesNotContain("untracked files", error);
        Assert.Empty(Git("tag"));
        Assert.Equal(1, exitCode);
    }

    private void ChangeTrackedFile() => File.WriteAllText(Path.Combine(_repository, "tracked.txt"), "second\n");

    private void AddUntrackedFile() => File.WriteAllText(Path.Combine(_repository, "untracked.txt"), "new\n");

    private (int ExitCode, string Error) RunTag()
    {
        var (exitCode, _, error) = Run("dotnet", "run", "--file", _script, "--", "tag");
        return (exitCode, error);
    }

    private string Git(params string[] arguments)
    {
        var (exitCode, output, error) = Run("git", arguments);
        Assert.True(exitCode == 0, $"git {string.Join(' ', arguments)} failed: {error}");
        return output;
    }

    private (int ExitCode, string Output, string Error) Run(string executable, params string[] arguments)
    {
        var info = new ProcessStartInfo(executable) { WorkingDirectory = _repository, RedirectStandardOutput = true, RedirectStandardError = true };
        foreach (var argument in arguments)
            info.ArgumentList.Add(argument);

        // Git sets GIT_DIR for some commands, for example "git rebase --exec" in a linked worktree.
        // With an inherited GIT_DIR, the Git commands of a test write into that repository.
        foreach (var name in RepositoryVariables)
            info.Environment.Remove(name);

        // The Git settings of the person, for example a global ignore file, must not change the result.
        info.Environment["GIT_CONFIG_GLOBAL"] = _gitConfig;
        info.Environment["GIT_CONFIG_NOSYSTEM"] = "1";
        // An empty global configuration still lets Git read the default global ignore file.
        info.Environment["XDG_CONFIG_HOME"] = _root.FullName;
        info.Environment["GIT_AUTHOR_NAME"] = "Test";
        info.Environment["GIT_AUTHOR_EMAIL"] = "test@example.com";
        info.Environment["GIT_COMMITTER_NAME"] = "Test";
        info.Environment["GIT_COMMITTER_EMAIL"] = "test@example.com";

        using var process = Process.Start(info)!;
        var output = process.StandardOutput.ReadToEndAsync();
        var error = process.StandardError.ReadToEndAsync();
        var finished = Task.WhenAll(output, error, process.WaitForExitAsync()).Wait(ProcessLimit);
        if (!finished)
            process.Kill(entireProcessTree: true);
        Assert.True(finished, $"{executable} did not finish in {ProcessLimit}.");
        return (process.ExitCode, output.Result, error.Result);
    }

    private static string[] ReadRepositoryVariables()
    {
        var info = new ProcessStartInfo("git") { RedirectStandardOutput = true };
        info.ArgumentList.Add("rev-parse");
        info.ArgumentList.Add("--local-env-vars");
        using var process = Process.Start(info)!;
        var output = process.StandardOutput.ReadToEndAsync();
        var finished = Task.WhenAll(output, process.WaitForExitAsync()).Wait(ProcessLimit);
        if (!finished)
            process.Kill(entireProcessTree: true);
        Assert.True(finished, $"git did not finish in {ProcessLimit}.");
        Assert.Equal(0, process.ExitCode);
        return output.Result.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
    }

    private static string FindRepositoryRoot()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
            if (File.Exists(Path.Combine(dir.FullName, "ClaudeTeam.slnx")))
                return dir.FullName;
        throw new InvalidOperationException("ClaudeTeam.slnx not found above the test output directory.");
    }
}
