using ClaudeTeam;

namespace ClaudeTeam.Tests;

public sealed class ShippedContentTests
{
    private static readonly string[] Forbidden =
    [
        "session-coordination", ".scratch", ".worktrees", "dotnet", "decisions.md", "NOT RE-DERIVED",
        "friction-scribe", "preset", "test-runner", "implementer-", "requirements-", "troubleshooter-",
    ];

    public static TheoryData<string> OwnNames => new() { "team-leader", "team-protocol", "start-teammate", "end-teammate" };

    private static string TextOf(string name) => name == "team-leader" ? LeaderAgent.Text : TeamSkills.Text(name);

    private static (string FrontMatter, string Body) Split(string text)
    {
        Assert.StartsWith("---\n", text);
        var end = text.IndexOf("\n---\n", 3, StringComparison.Ordinal);
        Assert.True(end > 0, "The front matter has no closing line.");
        return (text[4..end], text[(end + 5)..]);
    }

    private static string Body(string name) => Split(TextOf(name)).Body;

    private static string Resource(string skill, string file) => TeamSkills.ResourceText(skill, file);

    public static TheoryData<string, string> ResourceCases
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
    [MemberData(nameof(OwnNames))]
    public void First_body_line_invokes_the_local_skill(string name)
    {
        var first = Body(name).Split('\n').First(line => line.Trim().Length > 0);
        Assert.Equal($"Invoke the skill `{name}-local`. If the tool says `Unknown skill`, continue.", first);
    }

    [Theory]
    [MemberData(nameof(OwnNames))]
    public void Shipped_text_has_no_repository_conventions(string name)
    {
        var text = TextOf(name);
        foreach (var forbidden in Forbidden)
            Assert.DoesNotContain(forbidden, text, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Agent_front_matter_has_the_required_fields()
    {
        var (frontMatter, _) = Split(LeaderAgent.Text);
        var lines = frontMatter.Split('\n');
        Assert.Equal("name: team-leader", lines[0]);
        Assert.Contains("effort: low", lines);
        Assert.Contains("memory: local", lines);
        Assert.Contains(lines, line => line.StartsWith("description:"));
        Assert.Contains(lines, line => line.StartsWith("initialPrompt:") && line.Contains("team-protocol"));
        Assert.DoesNotContain(lines, line => line.StartsWith("model:"));
    }

    [Fact]
    public void Agent_body_invokes_team_protocol_after_the_local_line()
    {
        var lines = Body("team-leader").Split('\n').Where(line => line.Trim().Length > 0).ToList();
        Assert.Contains("team-protocol", lines[1]);
    }

    [Fact]
    public void Agent_confirms_its_own_load_to_the_operator()
    {
        Assert.Contains("`team-leader loaded`", LeaderAgent.Text);
        Assert.Contains("`team-leader loaded +local`", LeaderAgent.Text);
    }

    [Fact]
    public void Agent_uses_the_start_and_end_skills_and_repeats_no_procedure()
    {
        Assert.Contains("`start-teammate`", LeaderAgent.Text);
        Assert.Contains("`end-teammate`", LeaderAgent.Text);
        Assert.DoesNotContain("tmux list-panes", LeaderAgent.Text);
    }

    [Fact]
    public void Agent_keeps_long_running_roles_out_of_subagents()
        => Assert.Contains(
            "Never start a long-running role as a subagent without the approval of the operator.", LeaderAgent.Text);

    [Fact]
    public void Protocol_gives_both_load_lines_and_the_local_skill_location()
    {
        var text = TeamSkills.Text("team-protocol");
        Assert.Contains("`team-protocol loaded`", text);
        Assert.Contains("`team-protocol loaded +local`", text);
        Assert.Contains("in the `.claude/skills/` folder of the repository", text);
    }

    [Fact]
    public void Protocol_takes_report_path_model_and_count_from_the_assignment()
    {
        var text = TeamSkills.Text("team-protocol");
        Assert.Contains("creates no subagent", text);
        Assert.Contains("default model of the session", text);
        Assert.Contains("the base commit", text);
        Assert.DoesNotContain("Sonnet", text);
        Assert.DoesNotContain("Opus", text);
        Assert.Contains("agent type", text);
    }

    [Fact]
    public void Start_skill_checks_the_local_load_of_a_teammate()
    {
        var text = TeamSkills.Text("start-teammate");
        Assert.Contains("`team-protocol loaded +local`", text);
        Assert.Contains("team-protocol-local", text);
        Assert.Contains("A missing line is not a launch failure.", text);
    }

    [Fact]
    public void Start_skill_gives_psmux_and_powershell_forms()
    {
        var text = TeamSkills.Text("start-teammate");
        var pane = Resource("start-teammate", "pane.md");
        Assert.Contains("tmux list-panes -a -F '#{pane_id} #{pane_title}'", pane);
        Assert.Contains("psmux list-panes -a -F '#{pane_id} #{pane_title}'", pane);
        Assert.Contains("psmux capture-pane -p -t <pane id>", pane);
        Assert.Contains("$env:CLAUDE_CODE_EXPERIMENTAL_AGENT_TEAMS", text);
        Assert.DoesNotContain("not tested on Windows", pane);
        Assert.DoesNotContain("not tested on Windows", text);
        AssertChecksDecide(text);
    }

    [Fact]
    public void End_skill_gives_psmux_and_powershell_forms()
    {
        var text = TeamSkills.Text("end-teammate");
        var pane = Resource("end-teammate", "pane.md");
        Assert.Contains("psmux list-panes -a -F '#{pane_id} #{pane_title}'", pane);
        Assert.Contains("Get-Date", text);
        Assert.Contains("Start-Sleep", text);
        Assert.DoesNotContain("not tested on Windows", pane);
        Assert.DoesNotContain("not tested on Windows", text);
        AssertChecksDecide(text);
    }

    [Theory]
    [MemberData(nameof(OwnNames))]
    public void Shipped_text_never_tells_the_user_to_put_a_local_skill_in_the_user_profile(string name)
    {
        var sentences = TextOf(name).Split(['\n', '.'], StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
        foreach (var sentence in sentences.Where(s => s.Contains("-local")
                     && (s.Contains("user profile", StringComparison.OrdinalIgnoreCase) || s.Contains("~/.claude/skills"))))
            Assert.StartsWith("Do not", sentence);
    }

    [Fact]
    public void Protocol_forbids_a_local_skill_in_the_user_profile_and_says_why()
    {
        var text = TeamSkills.Text("team-protocol");
        Assert.Contains("Do not put a `-local` skill in the user profile.", text);
        Assert.Contains("A user profile skill hides a repository skill of the same name.", text);
    }

    [Fact]
    public void Start_skill_sends_one_reminder_and_then_tells_the_operator_when_the_local_line_is_missing()
    {
        var text = TeamSkills.Text("start-teammate");
        var section = text[text.IndexOf("## Confirm the protocol load", StringComparison.Ordinal)..];
        var reminder = section.IndexOf("send the teammate one message", StringComparison.Ordinal);
        var report = section.IndexOf("still lacks the line, tell the operator", StringComparison.Ordinal);

        Assert.True(reminder >= 0, "The section has no reminder step.");
        Assert.Equal(reminder, section.LastIndexOf("send the teammate one message", StringComparison.Ordinal));
        Assert.True(report > reminder, "The report to the operator must come after the reminder.");
        Assert.Contains("lacks `+local` when you need it", section);
        Assert.Contains("If you loaded `team-protocol-local` yourself, the line must be `team-protocol loaded +local`.", section);
        Assert.Contains("A missing line is not a launch failure.", section);
    }

    private static string PowerShellWaitStep()
    {
        var text = TeamSkills.Text("end-teammate");
        return Assert.Single(text.Split('\n'), line => line.TrimStart().StartsWith("- PowerShell", StringComparison.Ordinal) && line.Contains("Get-Date"));
    }

    [Fact]
    public void End_skill_wait_step_reads_member_names_only()
    {
        var text = TeamSkills.Text("end-teammate");

        Assert.Contains(
            """timeout 40 bash -c 'until python3 -I -c "import json,sys; sys.exit(sys.argv[2] in [m.get(\"name\") for m in json.load(open(sys.argv[1]))[\"members\"]])" "$0" "$1"; do sleep 1; done' ~/.claude/teams/<team>/config.json <name>""",
            text);
        var powerShell = PowerShellWaitStep();
        Assert.Contains("ConvertFrom-Json", powerShell);
        Assert.Contains(".members.name", powerShell);
        Assert.DoesNotContain("not tested on Windows", powerShell);
        Assert.DoesNotContain("grep", text);
        Assert.DoesNotContain("jq", text);
        Assert.DoesNotContain("-match '<name>'", text);
        Assert.Contains(
            "No entry in the `members` list of `~/.claude/teams/<team>/config.json` has the name.", text);
    }

    [Fact]
    public void End_skill_wait_step_does_not_confirm_on_a_read_error()
    {
        var text = TeamSkills.Text("end-teammate");

        Assert.Contains("Exit code 0 confirms that the name is gone. Any other exit code does not confirm it.", text);
        Assert.Contains(
            "The output `True` confirms that the name is gone. The output `False` does not confirm it.", text);
        var powerShell = PowerShellWaitStep();
        Assert.Contains("The output `False` does not confirm it. Any other result does not confirm it.", powerShell);
        Assert.Contains("catch { $gone = $false }", powerShell);
        Assert.Contains("[bool]$names", powerShell);
    }

    private static string MessageStateSection()
    {
        var text = TeamSkills.Text("team-protocol");
        var start = text.IndexOf("\n## Message state\n", StringComparison.Ordinal);
        Assert.True(start >= 0, "The team-protocol text has no `## Message state` section.");
        var end = text.IndexOf("\n## ", start + 1, StringComparison.Ordinal);
        return end < 0 ? text[start..] : text[start..end];
    }

    [Fact]
    public void Protocol_says_that_a_successful_send_is_not_a_read()
    {
        var section = MessageStateSection();
        Assert.Contains("A successful `SendMessage` result means that the message reached the inbox of the recipient.", section);
        Assert.Contains("It does not mean that the recipient read the message.", section);
        Assert.Contains("`~/.claude/teams/<team>/inboxes/<name>.json`", section);
        Assert.Contains("A message that is still in this file is not yet read.", section);
    }

    [Fact]
    public void Protocol_checks_a_late_idle_notice_against_the_inbox()
    {
        var section = MessageStateSection();
        Assert.Contains("If an idle notice arrives after you sent a newer message, read the inbox file of the teammate.", section);
        Assert.Contains("If the file is empty or holds only `[]`, the teammate has the message.", section);
        Assert.Contains("Wait for its reply, and do not treat the notice as a refusal.", section);
        Assert.DoesNotContain("timestamp", section, StringComparison.OrdinalIgnoreCase);
    }

    [Theory]
    [MemberData(nameof(ResourceCases))]
    public void Resource_text_has_no_repository_conventions_and_no_local_extension_line(string skill, string file)
    {
        var text = Resource(skill, file);
        foreach (var forbidden in Forbidden)
            Assert.DoesNotContain(forbidden, text, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("-local", text);
        Assert.False(text.StartsWith("---\n", StringComparison.Ordinal), "A resource file has no front matter.");
        Assert.DoesNotContain("Invoke the skill", text);
    }

    [Theory]
    [InlineData("start-teammate")]
    [InlineData("end-teammate")]
    public void Skill_selects_the_steps_by_backend_type_and_links_both_resource_files(string skill)
    {
        var text = TeamSkills.Text(skill);
        Assert.Contains("[`_resources/pane.md`](_resources/pane.md)", text);
        Assert.Contains("[`_resources/in-process.md`](_resources/in-process.md)", text);
        Assert.Contains("`backendType`", text);
        Assert.Contains("`tmux`", text);
        Assert.Contains("`in-process`", text);
        Assert.Contains("find the member entry by its `name` field in the `members` list", text);
        Assert.Contains("`backendType: \"in-process\"` and `tmuxPaneId: \"leader\"` in both modes", text);
        Assert.Contains("The entry of the leader does not show the mode of a teammate.", text);
    }

    [Theory]
    [InlineData("start-teammate")]
    [InlineData("end-teammate")]
    public void Skill_gives_a_bash_and_a_powershell_read_of_the_backend_type(string skill)
    {
        var text = TeamSkills.Text(skill);
        var lines = text.Split('\n');
        var bash = Assert.Single(lines, line => line.TrimStart().StartsWith("- bash: `python3 -I -c", StringComparison.Ordinal)
            && line.Contains("backendType"));
        Assert.Contains("m.get(\"name\")==sys.argv[2]", bash);
        var powerShell = Assert.Single(lines, line => line.TrimStart().StartsWith("- PowerShell", StringComparison.Ordinal)
            && line.Contains("backendType"));
        Assert.Contains("ConvertFrom-Json", powerShell);
        Assert.DoesNotContain("not tested on Windows", powerShell);
    }

    private static string[] CommandLines(string text, string startsWith, string contains)
        => text.Split('\n')
            .Select(line => line.Trim())
            .Where(line => line.StartsWith(startsWith, StringComparison.Ordinal) && line.Contains(contains))
            .ToArray();

    // The two skills repeat these commands on purpose: each skill must work when it is the only one loaded.
    [Theory]
    [InlineData("- bash: `python3", "backendType")]
    [InlineData("- PowerShell", "backendType")]
    public void The_backend_type_read_is_identical_in_both_skills(string startsWith, string contains)
    {
        var start = CommandLines(TeamSkills.Text("start-teammate"), startsWith, contains);
        var end = CommandLines(TeamSkills.Text("end-teammate"), startsWith, contains);
        Assert.Single(start);
        Assert.Equal(start, end);
    }

    [Fact]
    public void The_leader_entry_sentence_is_identical_in_both_skills()
    {
        const string note = "The entry of the leader does not show the mode of a teammate. "
                            + "It has `backendType: \"in-process\"` and `tmuxPaneId: \"leader\"` in both modes.";
        Assert.Contains(note, TeamSkills.Text("start-teammate"));
        Assert.Contains(note, TeamSkills.Text("end-teammate"));
    }

    [Theory]
    [InlineData("- tmux: `tmux list-panes")]
    [InlineData("- psmux: `psmux list-panes")]
    public void The_pane_list_command_is_identical_in_both_pane_files(string startsWith)
    {
        var start = CommandLines(Resource("start-teammate", "pane.md"), startsWith, "list-panes");
        var end = CommandLines(Resource("end-teammate", "pane.md"), startsWith, "list-panes");
        Assert.Single(start);
        Assert.Equal(start, end);
    }

    [Fact]
    public void Start_skill_fails_the_launch_when_no_entry_or_an_unknown_value_is_found()
    {
        var text = TeamSkills.Text("start-teammate");
        Assert.Contains("If no member entry has the name of the new teammate, the launch FAILED. Tell the operator.", text);
        Assert.Contains("If `backendType` has another value, the check failed. Stop and start no other agent. Copy the config entry, tell the operator, and wait for the decision of the operator.", text);
    }

    [Fact]
    public void Start_skill_holds_the_shared_checks_and_the_resources_do_not_repeat_them()
    {
        var text = TeamSkills.Text("start-teammate");
        Assert.Contains("CLAUDE_CODE_EXPERIMENTAL_AGENT_TEAMS", text);
        Assert.Contains("Call the built-in Agent tool", text);
        Assert.Contains("Start exactly one new agent in each message.", text);
        Assert.Contains("## Confirm the protocol load", text);
        foreach (var file in new[] { "pane.md", "in-process.md" })
        {
            var resource = Resource("start-teammate", file);
            Assert.DoesNotContain("CLAUDE_CODE_EXPERIMENTAL_AGENT_TEAMS", resource);
            Assert.DoesNotContain("Start exactly one new agent", resource);
            Assert.DoesNotContain("team-protocol loaded", resource);
            Assert.DoesNotContain("built-in Agent tool", resource);
        }
    }

    [Fact]
    public void End_skill_holds_the_request_and_the_wait_step_and_the_resources_do_not_repeat_them()
    {
        var text = TeamSkills.Text("end-teammate");
        Assert.Contains("\"type\": \"shutdown_request\"", text);
        Assert.Contains("timeout 40 bash -c", text);
        Assert.Contains("Get-Date", text);
        foreach (var file in new[] { "pane.md", "in-process.md" })
        {
            var resource = Resource("end-teammate", file);
            Assert.DoesNotContain("\"type\": \"shutdown_request\"", resource);
            Assert.DoesNotContain("timeout 40", resource);
            Assert.DoesNotContain("Get-Date", resource);
        }
    }

    [Fact]
    public void Start_pane_steps_hold_the_pane_checks_the_capture_and_the_stop_rule()
    {
        var pane = Resource("start-teammate", "pane.md");
        Assert.Contains("tmux list-panes -a -F", pane);
        Assert.Contains("`tmuxPaneId`", pane);
        Assert.Contains("`inboxes/` is `[]`", pane);
        Assert.Contains("tmux capture-pane -p -t <pane id>", pane);
        Assert.Contains("`TaskStop`", pane);
        Assert.DoesNotContain("in-process.md", pane);
    }

    [Fact]
    public void End_pane_steps_check_that_the_pane_is_absent()
    {
        var pane = Resource("end-teammate", "pane.md");
        Assert.Contains("The pane must be absent from the pane list.", pane);
        Assert.Contains("tmux list-panes -a -F '#{pane_id} #{pane_title}'", pane);
    }

    [Fact]
    public void Start_in_process_steps_need_two_checks_and_no_pane_or_inbox_file()
    {
        var steps = Resource("start-teammate", "in-process.md");
        Assert.Contains("`backendType` is `in-process`", steps);
        Assert.Contains("`ListAgents` lists it", steps);
        Assert.Contains("Do not require an inbox file.", steps);
        Assert.DoesNotContain("list-panes", steps);
        Assert.DoesNotContain("capture-pane", steps);
        Assert.DoesNotContain("tmuxPaneId", steps);
        Assert.DoesNotContain("pane.md", steps);
    }

    [Fact]
    public void Start_in_process_steps_stop_and_report_on_a_failed_check()
    {
        var steps = Resource("start-teammate", "in-process.md");
        Assert.Contains("If a check fails, stop and start no other agent.", steps);
        Assert.Contains("Copy the config entry as evidence, tell the operator, and wait for the decision of the operator.", steps);
    }

    [Fact]
    public void End_in_process_steps_judge_the_shutdown_by_the_wait_step_only()
    {
        var steps = Resource("end-teammate", "in-process.md");
        Assert.DoesNotContain("list-panes", steps);
        Assert.DoesNotContain("capture-pane", steps);
        Assert.Contains("Judge the shutdown only by the wait step for the member name.", steps);
        Assert.Contains("`shutdown_approved`", steps);
        Assert.Contains("This answer does not replace the wait step.", steps);
    }

    [Fact]
    public void The_stop_rule_about_another_pane_is_in_the_start_pane_steps_only()
    {
        const string rule = "A stop can close the pane of another agent.";
        Assert.Contains(rule, Resource("start-teammate", "pane.md"));
        Assert.DoesNotContain(rule, TeamSkills.Text("start-teammate"));
        Assert.DoesNotContain(rule, Resource("start-teammate", "in-process.md"));
        Assert.DoesNotContain("TaskStop", Resource("start-teammate", "in-process.md"));
    }

    [Fact]
    public void Start_skill_maps_each_backend_type_to_its_steps()
        => Assert.Contains(
            "\n4. If `backendType` is `tmux`, read [`_resources/pane.md`](_resources/pane.md) and run its checks."
            + "\n5. If `backendType` is `in-process`, read [`_resources/in-process.md`](_resources/in-process.md) and run its checks."
            + "\n6. If `backendType` has another value, the check failed. Stop and start no other agent. Copy the config entry, tell the operator, and wait for the decision of the operator.\n",
            TeamSkills.Text("start-teammate"));

    [Fact]
    public void End_skill_maps_each_backend_type_to_its_steps()
        => Assert.Contains(
            "\n   - The value `tmux` selects [`_resources/pane.md`](_resources/pane.md). "
            + "The value `in-process` selects [`_resources/in-process.md`](_resources/in-process.md). "
            + "With another value, or with no entry, tell the operator and stop.\n",
            TeamSkills.Text("end-teammate"));

    [Fact]
    public void End_skill_step_references_name_the_right_steps()
    {
        var text = TeamSkills.Text("end-teammate");
        Assert.Contains("\n2. Read the `backendType`", text);
        Assert.Contains("\n6. Read the file that step 2 selected, and run its checks.\n", text);
        Assert.Contains("\n7. Wait for the shutdown to finish.", text);
        Assert.Contains("Judge a shutdown by the checks in steps 6 and 7,", text);
        Assert.Contains("Always run the checks in steps 6 and 7.", text);
        Assert.Contains("The leader runs the checks in steps 6 and 7, and judges the shutdown only by those checks.", text);
    }

    private static void AssertChecksDecide(string text)
    {
        Assert.Contains("psmux can behave differently from tmux and give no error", text);
        Assert.Contains("never by the exit code of a multiplexer command", text);
    }
}
