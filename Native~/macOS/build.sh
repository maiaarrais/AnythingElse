#!/bin/sh
set -eu
cd "$(dirname "$0")/../.."
# Override when the active command-line SDK differs from the Xcode toolchain.
AE_SDK_PATH="${AE_SDK_PATH:-$(xcrun --sdk macosx --show-sdk-path)}"
xcrun clang -isysroot "$AE_SDK_PATH" -dynamiclib -fobjc-arc -fblocks \
  -arch arm64 -arch x86_64 -mmacosx-version-min=11.0 \
  -framework AVFoundation -framework Foundation \
  Native~/macOS/MicrophonePermission.m \
  -o Assets/Plugins/macOS/libAnythingElseMicrophone.dylib
