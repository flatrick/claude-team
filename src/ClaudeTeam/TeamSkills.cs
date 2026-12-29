namespace ClaudeTeam;

public static class TeamSkills
{
    public const string FileName = "SKILL.md";

    // Install order.
    public static IReadOnlyList<string> Names { get; } = ["team-protocol", "start-teammate", "end-teammate"];

    public static string ResourceName(string name)
        => $"skills/{name}/{FileName}";

    public static string Text(string name)
        => Installer.ReadEmbedded(ResourceName(name));

    public const string ResourceFolder = "_resources";

    // The resource files of a skill, in install order. Each one holds the steps of one teammate mode.
    public static IReadOnlyList<string> ResourceFiles(string name)
        => name is "start-teammate" or "end-teammate" ? ["pane.md", "in-process.md"] : [];

    public static string ResourceName(string name, string file)
        => $"skills/{name}/{ResourceFolder}/{file}";

    public static string ResourceText(string name, string file)
        => Installer.ReadEmbedded(ResourceName(name, file));

    public static string ResourceRepoPath(string repoRoot, string name, string file)
        => Path.Combine(repoRoot, ".claude", "skills", name, ResourceFolder, file);

    public static string ResourceGlobalPath(string home, string name, string file)
        => Path.Combine(home, ".claude", "skills", name, ResourceFolder, file);

    public static string RepoPath(string repoRoot, string name)
        => Path.Combine(repoRoot, ".claude", "skills", name, FileName);

    public static string GlobalPath(string home, string name)
        => Path.Combine(home, ".claude", "skills", name, FileName);

    public static IReadOnlyList<InstallResult> Install(InstallTarget target, string? repoRoot, string home, bool force,
        bool dryRun = false)
        =>
        [
            .. Names.SelectMany(name =>
            {
                var skillFolder = Path.Combine("skills", name);
                return Installer.Install(
                        target,
                        repoRoot,
                        home,
                        subfolder: skillFolder,
                        fileName: FileName,
                        text: Text(name),
                        force: force,
                        dryRun: dryRun)
                    .Concat(ResourceFiles(name).SelectMany(file => Installer.Install(
                        target,
                        repoRoot,
                        home,
                        subfolder: Path.Combine(skillFolder, ResourceFolder),
                        fileName: file,
                        text: ResourceText(name, file),
                        force: force,
                        dryRun: dryRun)));
            })
        ];

    // One warning that names each team skill with a file (the SKILL.md or a resource file) that is in neither
    // location, or null when none is missing.
    public static string? MissingWarning(string projectRoot, string home)
    {
        var missing = Names
            .Where(name => !File.Exists(RepoPath(projectRoot, name)) && !File.Exists(GlobalPath(home, name))
                           || ResourceFiles(name).Any(file =>
                               !File.Exists(ResourceRepoPath(projectRoot, name, file))
                               && !File.Exists(ResourceGlobalPath(home, name, file))))
            .ToList();

        return missing.Count == 0
            ? null
            : $"Warning: the team skills {string.Join(", ", missing)} are not in .claude/skills/ or ~/.claude/skills/. " +
              "Install them with: claude-team --install-leader-agent <repo|global|both>. " +
              "After an update of claude-team, run: claude-team --update <repo|global|both>";
    }
}
