// Claude may not change existing tests in the same turn as the C# code, or while that code has uncommitted changes.
// This stops Claude from "fixing" a failing test instead of the function it checks.
//
// The hook compares files instead of inspecting commands, because any list of write commands has gaps.
// UserPromptSubmit saves a baseline. After every tool call, and when Claude stops, the files are compared
// with it, and a forbidden change is undone. PreToolUse only gives an earlier answer for the edit tools.
// New test files are allowed. Exit code 2 reports to Claude through stderr.

const { execFileSync } = require("child_process");
const crypto = require("crypto");
const fs = require("fs");
const path = require("path");

const REPORT_TO_CLAUDE = 2;
const NON_BLOCKING_ERROR = 1;
const GUARD_FILES = [".claude/hooks/protect-tests.js", ".claude/settings.json"];
const LOCAL_SETTINGS = ".claude/settings.local.json";
const projectDir = path.resolve(__dirname, "..", "..");

function git(...args) {
    return execFileSync("git", args, { cwd: projectDir, encoding: "utf8", maxBuffer: 64 * 1024 * 1024 });
}

function listFiles(...args) {
    return [...new Set(git("ls-files", "-z", ...args).split("\0").filter(Boolean))];
}

const isTest = file => /^Tests\//i.test(file);
const isCode = file => /\.cs$/i.test(file) && !isTest(file);

function read(file) {
    try {
        return fs.readFileSync(path.join(projectDir, file));
    } catch (error) {
        if (error.code === "ENOENT")
            return null;
        throw error;
    }
}

// Git may convert line endings on checkout or stash, which is not a change to the test.
const withoutCr = content => content?.toString("latin1").replace(/\r\n/g, "\n");

function codeFingerprint() {
    const hash = crypto.createHash("sha256");
    for (const file of listFiles("--cached", "--others", "--exclude-standard").filter(isCode).sort()) {
        const content = read(file);
        if (content !== null)
            hash.update(`${file}\0${withoutCr(content)}\0`);
    }
    return hash.digest("hex");
}

function hasUncommittedCode() {
    return git("status", "--porcelain", "-z", "--untracked-files=all", "--no-renames")
        .split("\0")
        .some(entry => isCode(entry.slice(3)));
}

function snapshot(files) {
    return Object.fromEntries(files
        .map(file => [file, read(file)])
        .filter(([, content]) => content !== null)
        .map(([file, content]) => [file, content.toString("base64")]));
}

function saveBaseline(baselineFile) {
    const baseline = {
        codeWasUncommitted: hasUncommittedCode(),
        code: codeFingerprint(),
        tests: snapshot(listFiles("--cached").filter(isTest)),
        guards: snapshot(GUARD_FILES)
    };
    fs.mkdirSync(path.dirname(baselineFile), { recursive: true });
    fs.writeFileSync(baselineFile, JSON.stringify(baseline));
}

const codeIsChanged = baseline => baseline.codeWasUncommitted || codeFingerprint() !== baseline.code;

// Undoes changes to the saved files, and keeps the undone version in case the user made the change.
function restoreChanged(saved, rejectedDir) {
    const changed = Object.keys(saved).filter(file =>
        withoutCr(read(file)) !== withoutCr(Buffer.from(saved[file], "base64")));
    for (const file of changed) {
        const target = path.join(projectDir, file);
        const current = read(file);
        if (current !== null) {
            const copy = path.join(rejectedDir, file);
            fs.mkdirSync(path.dirname(copy), { recursive: true });
            fs.writeFileSync(copy, current);
        }
        fs.mkdirSync(path.dirname(target), { recursive: true });
        fs.writeFileSync(target, Buffer.from(saved[file], "base64"));
    }
    return changed;
}

function report(message) {
    console.error(`${message}\nDo not work around this hook: stop and explain to the user what should change and why. `
        + "To cover new behavior, create a new test file.");
    process.exitCode = REPORT_TO_CLAUDE;
}

function checkEditTarget(filePath, baseline) {
    const file = path.relative(projectDir, path.resolve(projectDir, filePath)).replace(/\\/g, "/").toLowerCase();
    const isIn = files => files.some(name => name.toLowerCase() === file);

    if (isIn([...GUARD_FILES, LOCAL_SETTINGS]))
        report("Blocked: only the user may change this hook and the Claude settings.");
    else if (isIn(Object.keys(baseline.tests)) && codeIsChanged(baseline))
        report("Blocked: existing tests must not change together with the code they check.");
}

function undoForbiddenChanges(baseline, stateDir) {
    const rejectedDir = path.join(stateDir, "rejected", String(Date.now()));
    const restored = restoreChanged(baseline.guards, rejectedDir);
    if (codeIsChanged(baseline))
        restored.push(...restoreChanged(baseline.tests, rejectedDir));
    if (restored.length > 0)
        report("Undone: existing tests must not change together with the code they check, "
            + "and only the user may change this hook and the Claude settings.\n"
            + `Restored: ${restored.join(", ")}\nThe undone versions are in ${rejectedDir}`);
}

function main(input) {
    const stateDir = path.join(git("rev-parse", "--absolute-git-dir").trim(), "protect-tests");
    const sessionId = String(input.session_id ?? "default").replace(/[^\w-]/g, "_");
    const baselineFile = path.join(stateDir, `${sessionId}.json`);

    if (input.hook_event_name === "UserPromptSubmit") {
        saveBaseline(baselineFile);
        return;
    }
    if (!fs.existsSync(baselineFile)) {
        saveBaseline(baselineFile);
        report("The protect-tests baseline was missing, so earlier changes in this turn were not checked. "
            + "A new one was saved. Tell the user.");
        return;
    }

    const baseline = JSON.parse(fs.readFileSync(baselineFile, "utf8"));
    if (input.hook_event_name === "PreToolUse")
        checkEditTarget(input.tool_input?.file_path ?? input.tool_input?.notebook_path ?? "", baseline);
    else
        undoForbiddenChanges(baseline, stateDir);
}

let input = {};
try {
    input = JSON.parse(fs.readFileSync(0, "utf8"));
    main(input);
} catch (error) {
    console.error(`The protect-tests hook failed: ${error.message}`);
    // Exit code 2 would reject the user's message, or keep Claude from ever stopping.
    const mustNotBlock = input.hook_event_name === "UserPromptSubmit" || input.stop_hook_active;
    process.exitCode = mustNotBlock ? NON_BLOCKING_ERROR : REPORT_TO_CLAUDE;
}
