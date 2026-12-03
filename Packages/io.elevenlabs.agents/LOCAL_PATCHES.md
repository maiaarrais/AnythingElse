# Local Unity packaging repair

Upstream: https://github.com/elevenlabs/unity
Release: v0.1.0
Commit: 2d50b2c68c8aa4eb0e84757188a91648aacca377

This is an embedded Unity package. Runtime, Editor and Plugins retain their original content and GUIDs. Vendor test source and its metadata are preserved in ignored folders.

Local packaging changes:
- Renamed upstream development-only TestProject to TestProject~ and Tests to Tests~ so Unity ignores them. The embedded package otherwise auto-enables the vendor tests, which require a separate NUnit test environment.
- Added stable .meta sidecars for import-visible files that lacked them, including documentation.
- Removed the Package Manager cache-only _fingerprint field from package.json.

Do not edit Library/PackageCache to maintain this fix. When upgrading the SDK, review whether the new release corrects these packaging issues before replacing this embedded copy.
