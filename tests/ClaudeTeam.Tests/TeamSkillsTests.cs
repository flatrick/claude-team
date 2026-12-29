using ClaudeTeam;

namespace ClaudeTeam.Tests;

public sealed class TeamSkillsTests : IDisposable
{
    private readonly DirectoryInfo _root = Directory.CreateTempSubdirectory("claude-team-tests-");
    private string Repo => Path.Combine(_root.FullName, "repo");
    private string Home => Path.Combine(_root.FullName, "home");

    public void Dispose() => _root.Delete(recursive: true);

    public static TheoryData<string> SkillNames => new() { "team-protocol", "start-teammate", "end-teammate" };

    [Theory]
    [MemberData(nameof(SkillNames))]
    public void Embedded_skill_text_has_lf_line_endings_only(string name)
    {
        var text = Installer.ReadEmbedded($"skills/{name}/SKILL.md");
        Assert.NotEmpty(text);
        Assert.DoesNotContain('\r', text);
    }

    public static TheoryData<string, string> Resources
    {
        get
        {
            var data = new TheoryData<string, string>();
            foreach (var skill in new[] { "start-teammate", "end-teammate" })
                foreach (var file in new[] { "pane.md", "in-process.md" })
                    data.Add(skill, file);
            return data;
        }
    }

    [Theory]
    [MemberData(nameof(Resources))]
    public void Embedded_resource_text_has_lf_line_endings_only(string skill, string file)
    {
        var text = Installer.ReadEmbedded($"skills/{skill}/_resources/{file}");
        Assert.NotEmpty(text);
        Assert.DoesNotContain('\r', text);
    }

    [Fact]
    public void Each_team_skill_lists_its_resource_files_in_install_order()
    {
        Assert.Empty(TeamSkills.ResourceFiles("team-protocol"));
        Assert.Equal(["pane.md", "in-process.md"], TeamSkills.ResourceFiles("start-teammate"));
        Assert.Equal(["pane.md", "in-process.md"], TeamSkills.ResourceFiles("end-teammate"));
    }

    private static void Put(string path, string text = "x")
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, text);
    }

    private void PutRepoSkill(string name)
    {
        Put(TeamSkills.RepoPath(Repo, name));
        foreach (var file in TeamSkills.ResourceFiles(name))
            Put(TeamSkills.ResourceRepoPath(Repo, name, file));
    }

    private void PutGlobalSkill(string name)
    {
        Put(TeamSkills.GlobalPath(Home, name));
        foreach (var file in TeamSkills.ResourceFiles(name))
            Put(TeamSkills.ResourceGlobalPath(Home, name, file));
    }

    [Fact]
    public void Warns_once_and_names_every_missing_skill_in_install_order()
    {
        var warning = TeamSkills.MissingWarning(Repo, Home);
        Assert.Equal(
            "Warning: the team skills team-protocol, start-teammate, end-teammate are not in .claude/skills/ or ~/.claude/skills/. " +
            "Install them with: claude-team --install-leader-agent <repo|global|both>. " +
            "After an update of claude-team, run: claude-team --update <repo|global|both>",
            warning);
    }

    [Fact]
    public void Names_only_the_missing_skill()
    {
        PutRepoSkill("team-protocol");
        PutGlobalSkill("start-teammate");
        var warning = TeamSkills.MissingWarning(Repo, Home);
        Assert.NotNull(warning);
        Assert.Contains("end-teammate", warning);
        Assert.DoesNotContain("team-protocol", warning);
        Assert.DoesNotContain("start-teammate", warning);
        Assert.Contains("--install-leader-agent", warning);
    }

    [Fact]
    public void No_warning_when_each_skill_is_in_at_least_one_location()
    {
        PutRepoSkill("team-protocol");
        PutGlobalSkill("start-teammate");
        PutRepoSkill("end-teammate");
        PutGlobalSkill("end-teammate");
        Assert.Null(TeamSkills.MissingWarning(Repo, Home));
    }

    [Fact]
    public void No_warning_when_two_copies_differ()
    {
        foreach (var name in TeamSkills.Names)
        {
            Put(TeamSkills.RepoPath(Repo, name), "one");
            Put(TeamSkills.GlobalPath(Home, name), "two");
            foreach (var file in TeamSkills.ResourceFiles(name))
            {
                Put(TeamSkills.ResourceRepoPath(Repo, name, file), "one");
                Put(TeamSkills.ResourceGlobalPath(Home, name, file), "two");
            }
        }
        Assert.Null(TeamSkills.MissingWarning(Repo, Home));
    }

    [Theory]
    [InlineData("start-teammate", "pane.md")]
    [InlineData("start-teammate", "in-process.md")]
    [InlineData("end-teammate", "pane.md")]
    [InlineData("end-teammate", "in-process.md")]
    public void Warns_and_names_the_skill_when_only_a_resource_file_is_missing(string skill, string file)
    {
        foreach (var name in TeamSkills.Names)
            PutRepoSkill(name);
        File.Delete(TeamSkills.ResourceRepoPath(Repo, skill, file));

        var warning = TeamSkills.MissingWarning(Repo, Home);

        Assert.NotNull(warning);
        Assert.Contains(skill, warning);
        Assert.Contains("--install-leader-agent", warning);
        Assert.Contains("--update", warning);
        foreach (var other in TeamSkills.Names.Where(name => name != skill))
            Assert.DoesNotContain(other, warning);
    }

    [Fact]
    public void No_warning_when_a_resource_file_is_in_the_other_location_than_its_skill_file()
    {
        foreach (var name in TeamSkills.Names)
            Put(TeamSkills.RepoPath(Repo, name));
        foreach (var name in TeamSkills.Names)
            foreach (var file in TeamSkills.ResourceFiles(name))
                Put(TeamSkills.ResourceGlobalPath(Home, name, file));
        Assert.Null(TeamSkills.MissingWarning(Repo, Home));
    }

    [Fact]
    public void Names_a_skill_once_when_its_skill_file_and_resource_files_are_all_missing()
    {
        PutRepoSkill("team-protocol");
        PutRepoSkill("start-teammate");
        var warning = TeamSkills.MissingWarning(Repo, Home)!;
        Assert.Equal(1, warning.Split("end-teammate").Length - 1);
    }
}
