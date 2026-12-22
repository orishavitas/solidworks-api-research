#!/usr/bin/env python3
"""Prepend YAML frontmatter to KB cards that have none. Run from the repo root. Idempotent."""
import collections
import json
import os
import re
import sys

KB = "kb"
TYPES = {"api-reference": "api-card", "cookbook": "recipe", "workflows": "workflow", "patterns": "pattern"}


def read(path):
    with open(path, encoding="utf-8", newline="") as f:
        return f.read()


def has_frontmatter(text):
    m = re.match(r"---[ \t]*\r?\n(.*?)\r?\n---[ \t]*(\r?\n|$)", text, re.S)
    return bool(m and re.search(r"(?m)^\w+:", m.group(1)))


def coverage_levels():
    """Class name -> level, from the confidence tables in kb/_meta/coverage-report.md."""
    levels = {}
    paths = [os.path.join(KB, d, "coverage-report.md") for d in ("_meta", "meta")]
    path = next((p for p in paths if os.path.isfile(p)), None)
    if not path:
        return levels
    current = None
    for line in read(path).splitlines():
        if line.startswith("#"):
            m = re.match(r"#+\s*(High|Medium|Low)\s+Confidence\b", line, re.I)
            current = m.group(1).lower() if m else None
        elif current and line.startswith("|"):
            cell = line.split("|")[1].strip().strip("*`")
            if re.fullmatch(r"[A-Z]\w+", cell) and cell != "Class":
                levels[cell] = current
    return levels


def slug(name):
    name = re.sub(r"^I(?=[A-Z][a-z])|^[ID](?=(?:Part|Sld)[A-Z])", "", name)
    name = re.sub(r"([a-z0-9])([A-Z])|([A-Z]+)([A-Z][a-z])",
                  lambda m: (m.group(1) or m.group(3)) + "-" + (m.group(2) or m.group(4)), name)
    return re.sub(r"[^a-z0-9]+", "-", name.lower()).strip("-")


def task_slugs(folders, stem, kind):
    full = slug(stem.replace("SldWorks", "Sldworks"))
    words = full.split("-")
    out = [full]
    if len(words) >= 3:
        out.append("-".join(words[1:]))
    out += [slug(f) for f in folders[1:]] or [slug(f) for f in folders]
    out.append(kind)
    seen = []
    for s in out:
        if s and s not in seen:
            seen.append(s)
    return seen[:4]


def labelled(text, label):
    """First line of the form 'Label: value' (bold, quote or list markers allowed)."""
    m = re.search(r"(?im)^[ \t>*_-]*" + label + r"[*_ \t]*:[*_ \t]*(.+)$", text)
    return m.group(1).strip() if m else ""


def build(rel, text, levels):
    parts = rel.split("/")
    folders, stem = parts[:-1], os.path.splitext(parts[-1])[0]
    top = next((p for p in folders if p in TYPES), None)
    kind = TYPES.get(top, "guide")
    prose = re.sub(r"(?ms)^[ \t]*```.*?^[ \t]*```", "", text)
    h1 = re.search(r"(?m)^#[ \t]+(.+?)[ \t#]*\r?$", prose)
    title = h1.group(1).strip() if h1 else stem

    m = re.match(r"(high|medium|low)\b", labelled(prose, "Confidence"), re.I)
    conf = m.group(1).lower() if m else levels.get(stem, "unknown")
    status = "stub" if re.search(r"stub|placeholder", labelled(prose, "Status"), re.I) else "unverified"

    fields = [
        ("title", json.dumps(title, ensure_ascii=False)),
        ("type", kind),
        ("layer", "B"),
    ]
    if top == "api-reference" and re.fullmatch(r"[ID][A-Z]\w+|EModelView", stem):
        fields.append(("interface", stem))
    fields += [
        ("tasks", "[" + ", ".join(task_slugs(folders, stem, kind)) + "]"),
        ("confidence", conf),
        ("sw_checked", "none"),
        ("verified_sw2021", "false"),
        ("status", status),
        ("compiles_csharp5", "unknown"),
    ]
    return fields


def main():
    if not os.path.isdir(KB):
        sys.exit("error: no kb/ folder here; run from the repo root")
    levels = coverage_levels()
    counts = collections.Counter()
    failed = []
    for root, dirs, files in os.walk(KB):
        dirs[:] = sorted(d for d in dirs if not (root == KB and d == "_meta"))
        for name in sorted(files):
            if not name.endswith(".md") or name in ("CONTEXT.md", "_index.md"):
                continue
            path = os.path.join(root, name)
            try:
                text = read(path)
            except (UnicodeDecodeError, OSError) as e:
                failed.append("%s: %s" % (path, e))
                continue
            bom = "\ufeff" if text.startswith("\ufeff") else ""
            text = text[len(bom):]
            if has_frontmatter(text):
                counts["skipped (already had frontmatter)"] += 1
                continue
            fields = build(os.path.relpath(path, KB).replace(os.sep, "/"), text, levels)
            eol = "\r\n" if "\r\n" in text else "\n"
            head = eol.join(["---"] + ["%s: %s" % f for f in fields] + ["---", "", ""])
            with open(path, "w", encoding="utf-8", newline="") as f:
                f.write(bom + head + text)
            d = dict(fields)
            counts["updated"] += 1
            counts["type " + d["type"]] += 1
            counts["confidence " + d["confidence"]] += 1
            counts["status " + d["status"]] += 1
    for key in sorted(counts):
        print("%-36s %d" % (key, counts[key]))
    if not counts:
        print("no cards found")
    for line in failed:
        print("FAILED " + line, file=sys.stderr)
    return 1 if failed else 0


if __name__ == "__main__":
    sys.exit(main())
