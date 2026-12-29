#!/bin/bash
# asks Codex something without its window: codextalk.sh FOLDER read-only|workspace-write ANSWERFILE "question"
C=$(ls -t "$LOCALAPPDATA"/OpenAI/Codex/bin/*/codex.exe 2>/dev/null | head -1); [ -x "$C" ] || { echo "Codex not found"; exit 2; }
timeout 1500 "$C" exec -C "$(cygpath -w "$1")" -s "$2" --skip-git-repo-check --color never -o "$(cygpath -w "$3")" "$4" < /dev/null > "$3.log" 2>&1; r=$?; echo "ended $r"; exit $r
