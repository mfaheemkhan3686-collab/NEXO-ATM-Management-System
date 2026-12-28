# NEXO ATM Management System

University Software Engineering Project — private academic release preparation.

## Candidate version
ATM v1.2 (Jira ATM-155). The approved candidate package is recorded in ATM-151; the Phase 6 academic QA gate is recorded in ATM-107 and ATM-6.

### Corrections
- Duplicate-account registration handling.
- Blank account-holder placeholder handling.
- Selected transaction statement amount color (deposit-only green).
- Nonpositive amount validation in Account.Deposit and Account.Withdraw (BUG-004).

### Recorded verification
- Historical system tests: 184 provisional Pass, 6 Fail, 3 Blocked, 3 Not Run (196 variants).
- Three earlier targeted manual defect retests are separate from model unit checks.
- v1.1 model checks: 16 Pass / 4 Fail; v1.2: 20 Pass / 0 Fail.
- Recorded Debug build: 0 errors, 9 existing warnings.

### Limitations
Full application regression and targeted v1.2 UI/database checks remain Not Run/deferred. .NET 6 support, dependency vulnerability, SQLite compatibility and documented environment risks remain unresolved. This is not production-ready or security-cleared software. Source contains demonstration authentication, sample data and machine-specific image paths; restrict to authorized private academic use and verify third-party image rights before distribution. Use synthetic data only.

### Repository and release status
Source import verified: all 47 candidate source/resource files match the approved ATM-151 archive at commit `da94c0579a63b1de720072e95b6d6dd8653452d8`. Release asset publication remains pending. No new build or runtime execution is claimed.

Jira: [ATM-155](https://muhammadmuzammil5125.atlassian.net/browse/ATM-155).
