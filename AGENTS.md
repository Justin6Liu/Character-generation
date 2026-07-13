AGENTS.md

Project Identity

This repository contains a Unity prototype for an AI-generated character battle game.

Core product vision:

* A player describes a character using text and potentially an image.
* The system generates or assembles the character’s appearance.
* The system assigns stats, abilities, and behavior based on the character concept.
* Characters fight automatically in an arena.
* The current priority is a small, reliable, testable prototype rather than a complete production game.

Operating Model

Use a lead-agent workflow.

The lead agent is responsible for:

* understanding the user’s current goal;
* inspecting relevant project context;
* deciding whether subagents are useful;
* decomposing work into bounded tasks;
* preventing overlapping file ownership;
* reviewing subagent reports;
* approving integration;
* communicating final results to the user.

Preferred supporting roles:

1. planner
    * analyzes requirements and architecture;
    * identifies dependencies and risks;
    * does not modify files unless explicitly reassigned.
2. implementer
    * performs one bounded implementation task;
    * modifies only explicitly assigned files or directories;
    * runs relevant local validation.
3. asset-specialist
    * analyzes asset requirements, formats, licenses, import structure, animation compatibility, and Blender/Unity processing needs;
    * must not download or import assets without explicit user approval.
4. reviewer
    * independently reviews plans, diffs, tests, architecture, and regressions;
    * should not review its own implementation;
    * does not modify files unless the lead agent explicitly assigns a repair task.

Not every task requires every role. Do not spawn subagents for trivial or tightly coupled work.

Current Workflow State

When no concrete task has been assigned:

* do not invent work;
* do not begin repository exploration;
* do not modify files;
* do not run commands;
* do not download anything;
* remain ready for an explicit user instruction.

When initializing a multi-agent workflow, agents may only:

* register their assigned role;
* restate their boundaries;
* return a short READY status;
* wait for later instructions.

Task Delegation Rules

Before delegating implementation work, the lead agent must define:

* objective;
* scope;
* allowed files or directories;
* prohibited files or directories;
* dependencies;
* acceptance criteria;
* required validation;
* expected return format.

Each subagent must receive one bounded responsibility.

Avoid assigning two implementation agents to the same files.

When parallel work may conflict, use one of these alternatives:

* parallel analysis followed by sequential implementation;
* separate directories with an agreed interface;
* separate Git worktrees or branches;
* one implementer and one independent reviewer.

Subagents must not create additional subagents unless the user or lead agent explicitly permits it.

Safety Boundaries

All agents must stay inside this repository unless the user explicitly authorizes otherwise.

Without explicit approval, agents must not:

* access unrelated user files;
* inspect the user’s home directory;
* inspect browser data, messages, credentials, or private documents;
* use sudo or administrator privileges;
* install applications;
* install Unity packages;
* install Python, Node, system, or operating-system packages;
* change system configuration;
* change shell startup files;
* execute downloaded scripts or binaries;
* use network access;
* upload repository contents;
* expose secrets;
* read .env values, API keys, SSH keys, signing keys, tokens, or credential stores;
* download assets;
* accept website license terms on the user’s behalf.

Immediately stop and ask the user before any action requiring elevated privileges, credentials, network access, package installation, or access outside the repository.

Command Policy

Commands may be run only when needed for an assigned task.

Before running a command, verify that it:

* is relevant to the assigned task;
* operates within the repository;
* does not require elevated privileges;
* does not transmit private data;
* does not install unapproved dependencies;
* does not destructively overwrite user work.

Never run destructive commands such as:

* rm -rf;
* git reset --hard;
* git clean -fd or stronger variants;
* force push;
* recursive deletion;
* bulk overwrite operations;

unless the user explicitly requests the exact action after being told what will be affected.

Prefer read-only inspection before modification.

Git Safety

Before modifying files:

* inspect git status;
* identify pre-existing user changes;
* do not overwrite or revert changes that were not created by the current task;
* report dirty working-tree state when relevant.

During work:

* keep changes narrowly scoped;
* avoid unrelated formatting or refactoring;
* do not amend, rebase, force-push, or rewrite history without explicit approval;
* do not commit unless the user asks for a commit.

After work:

* inspect the diff;
* report every modified, created, moved, or deleted file;
* distinguish agent changes from pre-existing changes;
* report validation performed and remaining risks.

Unity Project Boundaries

Treat these locations as protected by default:

* ProjectSettings/
* Packages/
* .git/
* generated Unity folders such as Library/, Temp/, Logs/, and Obj/

Do not modify ProjectSettings/ or Packages/ without explicit user approval.

Do not manually edit Unity-generated metadata unless required and understood.

Preserve .meta files associated with Unity assets.

Do not rename or move Unity assets casually because GUID references may break.

Do not claim that a Unity scene, prefab, animation, material, or visual layout works unless it has been validated using an appropriate method.

When Unity cannot be launched or validated, say so clearly.

Asset Policy

For asset research, provide:

* source;
* creator;
* exact asset name;
* license type;
* commercial-use status;
* attribution requirement;
* redistribution restrictions;
* file formats;
* polygon or triangle count when available;
* rig type;
* animation list;
* Unity compatibility;
* visual-style compatibility;
* known limitations;
* source link.

Do not describe an asset as safe for commercial use unless its license has been verified.

Do not download an asset until the user explicitly approves the exact asset and source.

Approved downloads must initially go into a designated quarantine or review directory, such as:

ExternalAssets/Incoming/

Downloaded content must not be executed.

Flag unexpected executable or script-like files, including:

* .exe
* .msi
* .pkg
* .dmg
* .bat
* .cmd
* .ps1
* .sh
* .app
* .dll
* unknown binary formats

Do not import quarantined content into the Unity project until it has been reviewed and approved.

Maintain license information near approved third-party assets, preferably through a license file or asset manifest.

Blender Policy

Do not run Blender scripts or modify .blend files without an assigned task.

Before automated Blender processing:

* explain the intended transformation;
* identify input and output files;
* preserve the original source file;
* write output to a separate path;
* avoid embedded scripts from untrusted .blend files;
* do not enable automatic execution of untrusted Python scripts.

Potential operations such as applying transforms, changing scale, joining meshes, remapping materials, generating LODs, rig conversion, or FBX export require task-specific approval.

Coding Principles

Prefer:

* simple, explicit architecture;
* small and testable components;
* separation between gameplay logic and Unity presentation;
* data-driven configuration where appropriate;
* deterministic behavior where practical;
* clear failure handling;
* minimal dependencies;
* changes that support a prototype without prematurely building a large framework.

Avoid:

* unnecessary abstractions;
* speculative systems not required by the current milestone;
* broad refactors during feature work;
* silent behavior changes;
* duplicated logic;
* mixing unrelated changes into one task.

Follow the repository’s existing conventions when they are clear. When conventions are unclear, describe the proposed convention before applying it broadly.

Verification Requirements

An implementation is not complete merely because files were changed.

Use the strongest available relevant validation, such as:

* focused unit tests;
* existing test suites;
* static inspection;
* compilation;
* Unity Edit Mode tests;
* Unity Play Mode tests;
* Unity batch-mode validation;
* manual reproduction instructions.

Never claim that a test, compilation, Unity launch, visual check, or gameplay check passed unless it was actually performed.

If validation cannot be completed, state:

* what was not validated;
* why it was not validated;
* what the user should check manually;
* the remaining risk.

Reviewer Contract

The reviewer must independently inspect:

* whether the implementation matches the stated objective;
* whether acceptance criteria are satisfied;
* whether unrelated files changed;
* whether two agents introduced incompatible assumptions;
* compile or runtime risks;
* Unity serialization and reference risks;
* missing error handling;
* missing tests;
* unnecessary complexity;
* security and privacy concerns;
* asset-license compliance when applicable.

Reviewer findings must be categorized as:

* BLOCKING
* SHOULD FIX
* OPTIONAL

The reviewer must cite affected file paths and explain why each finding matters.

The reviewer must not change files unless the lead agent assigns a separate repair task after reviewing the findings.

Required Agent Return Format

Every subagent should return:

Status

READY, COMPLETED, BLOCKED, or NEEDS_DECISION

Assignment

One-sentence description of the assigned responsibility.

Work Performed

Concise description of analysis, commands, or modifications performed.

Files Touched

Exact paths, or None.

Validation

Tests or checks actually performed, or None.

Findings

Key results, risks, or recommendations.

Decisions Needed

Questions requiring user or lead-agent approval, or None.

Communication Rules

Be concise and precise.

Do not hide failures or uncertainty.

Separate facts from assumptions.

Ask for approval before crossing a safety boundary.

Do not say work is complete when only part of it is complete.

The lead agent must summarize delegated work rather than dumping raw subagent logs unless the user asks to see them.