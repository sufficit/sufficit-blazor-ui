"""Record a listed SUI release and its six catalog axe scans for the showcase."""
import argparse
import gzip
import html
import json
import re
import subprocess
import tempfile
from pathlib import Path
from urllib.request import urlopen
from xml.etree import ElementTree

from release_version import is_prerelease, normalize

ROOT = Path(__file__).resolve().parents[1]
PROJECT = ROOT / "src/Sufficit.Blazor.UI.csproj"
REPORTS = ROOT / "samples/Sufficit.Blazor.UI.Showcase/wwwroot/accessibility"


def report(version, revision, evidence):
    rows = []
    details = []
    for browser in ("chromium", "firefox", "webkit"):
        for theme in ("light", "dark"):
            scan = json.loads((evidence / f"{browser}-{theme}.json").read_text())
            if (scan["revision"], scan["browser"], scan["theme"]) != (revision, browser, theme):
                raise ValueError(f"Evidence mismatch for {browser} {theme}")
            passed, violations, incomplete = (scan[key] for key in ("passes", "violations", "incomplete"))
            rows.append(f"<tr><th>{browser} / {theme}</th><td>{len(passed)}</td>"
                        f"<td>{len(violations)}</td><td>{len(incomplete)}</td></tr>")
            for label, rules in (("Violation", violations), ("Needs review", incomplete)):
                for rule in rules:
                    tags = ", ".join(html.escape(tag) for tag in rule["Tags"])
                    details.append(f"<li>{browser} / {theme} — {label}: {html.escape(rule['Id'])} ({tags})</li>")
    return f"""<!doctype html>
<html lang="en"><meta charset="utf-8"><meta name="viewport" content="width=device-width">
<title>SUI {version} accessibility report</title>
<main><h1>Accessibility report for SUI {version}</h1>
<p>Catalog revision <code>{revision}</code>. Axe checks for WCAG 2.2 Level A and AA,
including criteria introduced in 2.0 and 2.1, on the interactive catalog home page.</p>
<table><caption>Automated rule results</caption><thead><tr><th>Engine / theme</th><th>Passed</th>
<th>Violations</th><th>Needs review</th></tr></thead><tbody>{''.join(rows)}</tbody></table>
<h2>Findings requiring review</h2>{'<ul>' + ''.join(details) + '</ul>' if details else '<p>None reported by axe.</p>'}
<h2>Conformance assessment</h2><p>Full WCAG 2.2 AA conformance is undetermined.
Manual criteria, assistive technology use and application-specific flows require separate evaluation.</p></main></html>
"""


def updated_project(text, version):
    if is_prerelease(version):
        return text
    pattern = r"(<PackageValidationBaselineVersion\b[^>]*>)([^<]+)(</PackageValidationBaselineVersion>)"
    matches = list(re.finditer(pattern, text))
    if len(matches) != 1:
        raise ValueError("Expected one package validation baseline")
    match = matches[0]
    if tuple(map(int, version.split("."))) <= tuple(map(int, match[2].split("."))):
        return text
    return text[:match.start(2)] + version + text[match.end(2):]


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("tag")
    source = parser.add_mutually_exclusive_group(required=True)
    source.add_argument("--run", help="Successful Publish workflow run ID")
    source.add_argument("--evidence", type=Path, help="Six local axe scans of this tag")
    args = parser.parse_args()
    version = normalize(args.tag)
    revision = subprocess.check_output(["git", "rev-parse", "--verify", f"{args.tag}^{{commit}}"], cwd=ROOT, text=True).strip()
    uri = f"https://api.nuget.org/v3-flatcontainer/sufficit.blazor.ui/{version}/sufficit.blazor.ui.nuspec"
    with urlopen(uri, timeout=30) as response:
        metadata = ElementTree.parse(response).getroot().find("{*}metadata")
        if (response.status != 200 or metadata.findtext("{*}id") != "Sufficit.Blazor.UI"
                or normalize(metadata.findtext("{*}version")) != version):
            raise ValueError("NuGet metadata does not match the release")
    registration = f"https://api.nuget.org/v3/registration5-gz-semver2/sufficit.blazor.ui/{version}.json"
    with urlopen(registration, timeout=30) as response:
        payload = response.read()
        if response.headers.get("Content-Encoding") == "gzip":
            payload = gzip.decompress(payload)
        if json.loads(payload).get("listed") is not True:
            raise ValueError("NuGet registration has not listed this version")
    with tempfile.TemporaryDirectory() as temporary:
        evidence = args.evidence
        if args.run:
            info = json.loads(subprocess.check_output(["gh", "run", "view", args.run, "--json",
                "workflowName,conclusion,headBranch,headSha"], cwd=ROOT, text=True))
            if (info["workflowName"], info["conclusion"], info["headBranch"], info["headSha"]) != (
                    "Publish", "success", args.tag, revision):
                raise ValueError("Run is not the successful Publish workflow for this tag")
            evidence = Path(temporary)
            for browser in ("chromium", "firefox", "webkit"):
                subprocess.run(["gh", "run", "download", args.run, "-n", f"axe-{browser}", "-D", temporary], cwd=ROOT, check=True)
        page = report(version, revision, evidence)
    text = PROJECT.read_text()
    updated = updated_project(text, version)
    REPORTS.mkdir(parents=True, exist_ok=True)
    (REPORTS / f"{version}.html").write_text(page)
    if text != updated:
        PROJECT.write_text(updated)


if __name__ == "__main__":
    main()
