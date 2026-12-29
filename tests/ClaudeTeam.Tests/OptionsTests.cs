using ClaudeTeam;

namespace ClaudeTeam.Tests;

public class OptionsTests
{
    [Fact]
    public void No_arguments_gives_defaults()
    {
        var options = Assert.IsType<Options>(Options.Parse([]).Options);
        Assert.Null(options.Session);
        Assert.False(options.DryRun);
        Assert.False(options.Help);
        Assert.Empty(options.Forwarded);
        Assert.Null(options.InstallPeerRule);
        Assert.False(options.Force);
    }

    [Fact]
    public void Parses_every_option_and_forwards_the_rest()
    {
        var options = Options.Parse(["--session", "x", "--dry-run", "--", "--model", "opus", "--dry-run"]).Options!;
        Assert.Equal("x", options.Session);
        Assert.True(options.DryRun);
        Assert.Equal(["--model", "opus", "--dry-run"], options.Forwarded);
    }

    [Fact]
    public void Parses_version()
    {
        Assert.True(Options.Parse(["--version"]).Options!.Version);
        Assert.False(Options.Parse([]).Options!.Version);
    }

    [Fact]
    public void Rejects_a_short_version_alias()
    {
        var result = Options.Parse(["-v"]);
        Assert.Null(result.Options);
        Assert.Equal("Unknown option '-v'. Put Claude arguments after --.", result.Error);
    }

    [Fact]
    public void Version_with_an_unknown_option_fails()
    {
        var result = Options.Parse(["--version", "--unknown"]);
        Assert.Null(result.Options);
        Assert.Equal("Unknown option '--unknown'. Put Claude arguments after --.", result.Error);
    }

    [Theory]
    [InlineData("--version", "--help")]
    [InlineData("--help", "--version")]
    public void Version_and_help_set_both_flags(string first, string second)
    {
        var options = Options.Parse([first, second]).Options!;
        Assert.True(options.Version);
        Assert.True(options.Help);
    }

    [Theory]
    [InlineData("-h")]
    [InlineData("--help")]
    public void Parses_help(string flag) => Assert.True(Options.Parse([flag]).Options!.Help);

    [Theory]
    [InlineData("repo", InstallTarget.Repo)]
    [InlineData("global", InstallTarget.Global)]
    [InlineData("both", InstallTarget.Both)]
    [InlineData("BOTH", InstallTarget.Both)]
    public void Parses_install_peer_rule(string value, InstallTarget expected)
    {
        var options = Options.Parse(["--install-peer-rule", value, "--force"]).Options!;
        Assert.Equal(expected, options.InstallPeerRule);
        Assert.True(options.Force);
    }

    [Theory]
    [InlineData("repo", InstallTarget.Repo)]
    [InlineData("GLOBAL", InstallTarget.Global)]
    [InlineData("both", InstallTarget.Both)]
    public void Parses_install_leader_agent(string value, InstallTarget expected)
    {
        var options = Options.Parse(["--install-leader-agent", value, "--force"]).Options!;
        Assert.Equal(expected, options.InstallLeaderAgent);
        Assert.Null(options.InstallPeerRule);
        Assert.True(options.Force);
    }

    [Fact]
    public void Accepts_both_install_options_in_one_run()
    {
        var options = Options.Parse(["--install-peer-rule", "repo", "--install-leader-agent", "global"]).Options!;
        Assert.Equal(InstallTarget.Repo, options.InstallPeerRule);
        Assert.Equal(InstallTarget.Global, options.InstallLeaderAgent);
    }

    [Theory]
    [InlineData("--install-peer-rule", "0")]
    [InlineData("--install-peer-rule", "2")]
    [InlineData("--install-peer-rule", "7")]
    [InlineData("--install-peer-rule", "-1")]
    [InlineData("--install-peer-rule", "repo,global")]
    [InlineData("--install-peer-rule", "global,both")]
    [InlineData("--install-peer-rule", " repo ")]
    [InlineData("--install-leader-agent", "0")]
    [InlineData("--install-leader-agent", "2")]
    [InlineData("--install-leader-agent", "7")]
    [InlineData("--install-leader-agent", "-1")]
    [InlineData("--install-leader-agent", "repo,global")]
    [InlineData("--install-leader-agent", "global,both")]
    [InlineData("--install-leader-agent", " repo ")]
    public void Rejects_numeric_list_and_padded_install_targets(string option, string value)
    {
        var result = Options.Parse([option, value, "--force"]);
        Assert.Null(result.Options);
        Assert.Equal($"Supply repo, global, or both after {option}.", result.Error);
    }

    [Theory]
    [InlineData("--install-leader-agent")]
    [InlineData("--install-leader-agent", "elsewhere")]
    [InlineData("--session")]
    [InlineData("--session", "--")]
    [InlineData("--session", "a.b")]
    [InlineData("--session", "a:b")]
    [InlineData("--session", " ")]
    [InlineData("--session", "my repo")]
    [InlineData("--session", "a\tb")]
    [InlineData("--session", " leading")]
    [InlineData("--install-peer-rule")]
    [InlineData("--install-peer-rule", "elsewhere")]
    [InlineData("--force")]
    [InlineData("--unknown")]
    public void Rejects_invalid_input(params string[] args)
    {
        var result = Options.Parse(args);
        Assert.Null(result.Options);
        Assert.False(string.IsNullOrWhiteSpace(result.Error));
    }

    [Theory]
    [InlineData("my repo")]
    [InlineData("a\tb")]
    [InlineData(" leading")]
    [InlineData("a.b")]
    [InlineData("a:b")]
    public void Session_name_rejection_names_the_whitespace_rule(string name)
    {
        var result = Options.Parse(["--session", name]);
        Assert.Null(result.Options);
        Assert.Equal("Use a nonempty session name without whitespace, control characters, periods, or colons.", result.Error);
    }

    [Theory]
    [InlineData("repo", InstallTarget.Repo)]
    [InlineData("GLOBAL", InstallTarget.Global)]
    [InlineData("Both", InstallTarget.Both)]
    public void Parses_update_in_any_letter_case(string value, InstallTarget expected)
    {
        var options = Options.Parse(["--update", value, "--dry-run"]).Options!;
        Assert.Equal(expected, options.Update);
        Assert.True(options.DryRun);
        Assert.Null(options.InstallPeerRule);
        Assert.Null(options.InstallLeaderAgent);
    }

    [Fact]
    public void Update_is_null_by_default() => Assert.Null(Options.Parse([]).Options!.Update);

    [Theory]
    [InlineData("--update")]
    [InlineData("--update", "elsewhere")]
    [InlineData("--update", "0")]
    [InlineData("--update", "repo,global")]
    [InlineData("--update", " repo ")]
    public void Rejects_a_missing_or_unknown_update_target(params string[] args)
    {
        var result = Options.Parse(args);
        Assert.Null(result.Options);
        Assert.Equal("Supply repo, global, or both after --update.", result.Error);
    }

    [Theory]
    [InlineData("--update", "repo", "--install-leader-agent", "repo")]
    [InlineData("--install-peer-rule", "global", "--update", "repo")]
    [InlineData("--update", "both", "--install-peer-rule", "repo", "--force")]
    public void Rejects_update_with_an_install_option(params string[] args)
    {
        var result = Options.Parse(args);
        Assert.Null(result.Options);
        Assert.Equal("Use --update without --install-peer-rule or --install-leader-agent.", result.Error);
    }

    [Fact]
    public void Force_with_only_update_stays_rejected()
    {
        var result = Options.Parse(["--update", "repo", "--force"]);
        Assert.Null(result.Options);
        Assert.Equal("Use --force only with --install-peer-rule or --install-leader-agent.", result.Error);
    }

    [Fact]
    public void In_process_is_off_by_default() => Assert.False(Options.Parse([]).Options!.InProcess);

    [Theory]
    [InlineData("--in-process")]
    [InlineData("-ip")]
    public void Parses_in_process_in_both_forms(string flag) => Assert.True(Options.Parse([flag]).Options!.InProcess);

    [Fact]
    public void Both_in_process_forms_together_parse()
        => Assert.True(Options.Parse(["--in-process", "-ip"]).Options!.InProcess);

    [Fact]
    public void In_process_after_the_separator_is_forwarded_unchanged()
    {
        var options = Options.Parse(["--", "-ip"]).Options!;
        Assert.False(options.InProcess);
        Assert.Equal(["-ip"], options.Forwarded);
    }

    [Fact]
    public void In_process_with_session_and_dry_run_sets_all_three()
    {
        var options = Options.Parse(["--in-process", "--session", "demo", "--dry-run"]).Options!;
        Assert.True(options.InProcess);
        Assert.Equal("demo", options.Session);
        Assert.True(options.DryRun);
    }

    [Theory]
    [InlineData("--in-process", "--install-leader-agent", "repo")]
    [InlineData("--install-peer-rule", "repo", "-ip")]
    [InlineData("-ip", "--update", "global")]
    [InlineData("--update", "repo", "--in-process", "--dry-run")]
    public void In_process_with_an_install_or_update_option_fails(params string[] args)
    {
        var result = Options.Parse(args);
        Assert.Null(result.Options);
        Assert.Equal("Use --in-process only when you start a session.", result.Error);
    }

    [Theory]
    [InlineData("--help")]
    [InlineData("--version")]
    [InlineData("--help", "--install-leader-agent", "repo")]
    [InlineData("--version", "--update", "repo")]
    public void In_process_with_help_or_version_parses(params string[] others)
    {
        var options = Options.Parse(["--in-process", .. others]).Options!;
        Assert.True(options.InProcess);
    }
}
