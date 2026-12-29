#!/bin/bash
# Codex runs the open Unity: codexunity.sh ANSWERFILE "task"   (asked for by the user, strongest setting)
C=$(ls -t "$LOCALAPPDATA"/OpenAI/Codex/bin/*/codex.exe 2>/dev/null | head -1); R=C:/Users/addu3/Desktop/wizworld
timeout 7200 "$C" exec -C "$R/codex_work/unity" --add-dir "$R/WizWorld" -s workspace-write --skip-git-repo-check --color never -m gpt-6.3-astra -c model_reasoning_effort='"max"' -c web_search='"live"' -o "$(cygpath -w "$1")" "$2" < /dev/null > "$1.log" 2>&1; r=$?; echo "ended $r"; exit $r
