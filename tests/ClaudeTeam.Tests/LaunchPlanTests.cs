using ClaudeTeam;

namespace ClaudeTeam.Tests;

public class LaunchPlanTests
{
    private static LaunchInputs Inputs(bool windows = false, bool insidePane = false, bool hasAgent = true, string[]? forwarded = null,
        bool inProcess = false)
        => new(Session: "claude-team", WorkingDirectory: "/src/claude team", IsWindows: windows,
            InsidePane: insidePane, HasTeamLeaderAgent: hasAgent, Forwarded: forwarded ?? [], InProcess: inProcess);

    [Fact]
    public void Outside_a_pane_on_linux_starts_an_attached_tmux_session_with_the_variable()
    {
        var plan = LaunchPlan.Build(Inputs());
        var command = Assert.Single(plan.Commands);
        Assert.Equal("tmux", command.File);
        Assert.Equal(
            ["new-session", "-s", "claude-team", "-c", "/src/claude team", "-e", "CLAUDE_CODE_EXPERIMENTAL_AGENT_TEAMS=1",
             "claude", "--agent", "team-leader", "--teammate-mode", "tmux", "--name", "claude-team",
             "--append-system-prompt", "claude-team-leader"],
            command.Arguments);
        Assert.Equal("tmux", plan.Backend);
    }

    [Fact]
    public void Inside_a_pane_creates_a_detached_session_and_switches_to_it()
    {
        var plan = LaunchPlan.Build(Inputs(insidePane: true));
        Assert.Equal(2, plan.Commands.Count);
        Assert.Equal(["new-session", "-d", "-s", "claude-team", "-c", "/src/claude team"], plan.Commands[0].Arguments.Take(6));
        Assert.Equal(["switch-client", "-t", "=claude-team"], plan.Commands[1].Arguments);
    }

    [Fact]
    public void On_windows_uses_psmux_and_omits_the_working_directory()
    {
        var plan = LaunchPlan.Build(Inputs(windows: true));
        var command = Assert.Single(plan.Commands);
        Assert.Equal("psmux", command.File);
        Assert.DoesNotContain("-c", command.Arguments);
        Assert.DoesNotContain(command.Arguments, argument => argument.Contains(' '));
    }

    [Fact]
    public void Without_the_agent_file_drops_only_the_agent_flag()
    {
        var arguments = Assert.Single(LaunchPlan.Build(Inputs(hasAgent: false)).Commands).Arguments;
        Assert.DoesNotContain("--agent", arguments);
        Assert.Contains("--teammate-mode", arguments);
        Assert.Contains("--append-system-prompt", arguments);
        Assert.Contains("CLAUDE_CODE_EXPERIMENTAL_AGENT_TEAMS=1", arguments);
    }

    [Fact]
    public void Forwarded_arguments_go_last()
    {
        var arguments = Assert.Single(LaunchPlan.Build(Inputs(forwarded: ["--model", "opus"])).Commands).Arguments;
        Assert.Equal(["--model", "opus"], arguments.TakeLast(2));
    }

    [Fact]
    public void Validate_on_windows_rejects_a_forwarded_argument_with_a_space_and_names_it()
    {
        var error = LaunchPlan.Validate(Inputs(windows: true, forwarded: ["--append-system-prompt", "a b"]));
        Assert.NotNull(error);
        Assert.Contains("a b", error);
    }

    [Fact]
    public void Validate_on_linux_accepts_a_forwarded_argument_with_a_space()
        => Assert.Null(LaunchPlan.Validate(Inputs(windows: false, forwarded: ["--append-system-prompt", "a b"])));

    [Fact]
    public void Validate_on_windows_accepts_forwarded_arguments_without_whitespace()
        => Assert.Null(LaunchPlan.Validate(Inputs(windows: true, forwarded: ["--append-system-prompt", "ab"])));

    [Fact]
    public void Validate_on_windows_names_the_first_argument_with_a_tab()
    {
        var error = LaunchPlan.Validate(Inputs(windows: true, forwarded: ["ok", "x\ty", "p q"]));
        Assert.NotNull(error);
        Assert.Contains("x\ty", error);
        Assert.DoesNotContain("p q", error);
    }

    [Fact]
    public void In_process_writes_the_in_process_mode_after_teammate_mode()
    {
        var arguments = Assert.Single(LaunchPlan.Build(Inputs(inProcess: true)).Commands).Arguments;
        Assert.Equal(
            ["claude", "--agent", "team-leader", "--teammate-mode", "in-process", "--name", "claude-team",
             "--append-system-prompt", "claude-team-leader"],
            arguments.SkipWhile(argument => argument != "claude"));
    }

    [Fact]
    public void In_process_on_linux_outside_a_pane_runs_one_tmux_command_with_only_the_mode_changed()
    {
        var normal = Assert.Single(LaunchPlan.Build(Inputs()).Commands);
        var inProcess = Assert.Single(LaunchPlan.Build(Inputs(inProcess: true)).Commands);
        Assert.Equal("tmux", inProcess.File);
        Assert.Equal(
            ["new-session", "-s", "claude-team", "-c", "/src/claude team", "-e", "CLAUDE_CODE_EXPERIMENTAL_AGENT_TEAMS=1"],
            inProcess.Arguments.Take(7));
        Assert.Equal(
            normal.Arguments.Select(argument => argument == "tmux" ? "in-process" : argument),
            inProcess.Arguments);
    }

    [Fact]
    public void In_process_inside_a_pane_still_creates_a_detached_session_and_switches()
    {
        var plan = LaunchPlan.Build(Inputs(insidePane: true, inProcess: true));
        Assert.Equal(2, plan.Commands.Count);
        Assert.Contains("-d", plan.Commands[0].Arguments);
        Assert.Equal(["switch-client", "-t", "=claude-team"], plan.Commands[1].Arguments);
    }

    [Fact]
    public void In_process_on_windows_uses_psmux_without_a_working_directory()
    {
        var plan = LaunchPlan.Build(Inputs(windows: true, inProcess: true));
        var command = Assert.Single(plan.Commands);
        Assert.Equal("psmux", command.File);
        Assert.DoesNotContain("-c", command.Arguments);
        Assert.Contains("in-process", command.Arguments);
    }

    [Fact]
    public void In_process_on_windows_still_rejects_a_forwarded_argument_with_whitespace()
    {
        var error = LaunchPlan.Validate(Inputs(windows: true, inProcess: true, forwarded: ["--append-system-prompt", "a b"]));
        Assert.NotNull(error);
        Assert.Contains("a b", error);
        Assert.Null(LaunchPlan.Validate(Inputs(windows: true, inProcess: true, forwarded: ["--model", "opus"])));
    }

    [Fact]
    public void In_process_keeps_the_forwarded_arguments_last_and_unchanged()
    {
        var arguments = Assert.Single(
            LaunchPlan.Build(Inputs(inProcess: true, forwarded: ["--teammate-mode", "tmux"])).Commands).Arguments;
        Assert.Equal(["--teammate-mode", "tmux"], arguments.TakeLast(2));
    }
}
