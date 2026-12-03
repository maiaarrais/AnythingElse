#!/bin/zsh
set -eu

# Launch the Editor as an app instead of as a child of Unity Hub.
# macOS can otherwise attribute its microphone request to the Hub.
AE_PROJECT_ROOT="$(cd -- "$(dirname -- "$0")/.." && pwd)"
AE_EDITOR_VERSION="$(sed -n 's/^m_EditorVersion: //p' "$AE_PROJECT_ROOT/ProjectSettings/ProjectVersion.txt")"
AE_EDITOR_APP="/Applications/Unity/Hub/Editor/$AE_EDITOR_VERSION/Unity.app"

if [[ ! -d "$AE_EDITOR_APP" ]]; then
    print -u2 "Unity $AE_EDITOR_VERSION was not found at: $AE_EDITOR_APP"
    exit 1
fi

print "Opening AnythingElse directly in Unity $AE_EDITOR_VERSION."
print "If the project is already open, quit that Editor first and run this again."
/usr/bin/open -n -a "$AE_EDITOR_APP" --args -projectPath "$AE_PROJECT_ROOT"
