# In-process steps for a started teammate

Use these steps when `backendType` of the member entry is `in-process`.
An in-process teammate runs inside the process of the leader and has no pane.
Do not report the start as failed because the member has no pane.
After the Agent call returns, both checks must pass:

1. `backendType` is `in-process` in the member entry of the agent.
2. The agent must be active. Either it sent a first message or progress report, or `ListAgents` lists it.

The inbox file of an in-process teammate does not exist until its first message. Do not require an inbox file.
If a check fails, stop and start no other agent.
Copy the config entry as evidence, tell the operator, and wait for the decision of the operator.
