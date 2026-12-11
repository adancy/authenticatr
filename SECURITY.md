# Security Policy

Authenticatr is an authentication server, so we take security reports seriously and would much rather hear about a problem privately than see it in a public issue.

## Supported versions

Versions released while Authenticatr was a commercial product are no longer supported - see "Upgrading from a commercial version" below. The latest version published on GitHub may receive limited support and updates on a "best efforts" basis.

## Reporting a vulnerability

**Please do not report security vulnerabilities through public GitHub issues, discussions or pull requests.**

Instead please use GitHub's private vulnerability reporting by opening the **Security** tab of this repository and choose **Report a vulnerability**.

Please include as much of the following as you can:

- the version of Authenticatr and of Windows you tested on
- which component is affected (RADIUS server, web API, Admin application, installer)
- steps to reproduce, or a proof of concept
- what an attacker could achieve

Authenticatr is maintained on a best-effort basis with no guaranteed support, but we will acknowledge your report as soon as we can, keep you informed of progress, and credit you in the release notes unless you would prefer not to be named.

## Upgrading from a commercial version

Commercial versions of Authenticatr encrypted every installation's database with the same built-in key, and shipped with the same default RADIUS shared secret. Both values appear in this source code (they are needed to migrate old installations), so **anyone who obtains the `authenticatr.db` file from an un-upgraded installation can read its users' TOTP secrets.**

If you run a commercial version, upgrade to the latest release. On first run it moves the database to `%ProgramData%\Lothian Productions\Authenticatr`, re-encrypts it with a random key unique to the machine (protected with Windows DPAPI), deletes the old copy, and replaces the old default RADIUS shared secret. Remember to update the shared secret on your RADIUS clients afterwards.

Back up `db.key` together with `authenticatr.db`: the database cannot be opened without it, and the key only works on the machine that created it.

## Known limitations

- **Web API:** the optional web API (off by default) uses plain HTTP and has no rate limiting. If you enable it, bind it to `127.0.0.1` or a trusted management network only, and never expose it to the internet.
- **Blast-RADIUS (CVE-2024-3596):** Authenticatr validates the Message-Authenticator attribute and rejects requests where it fails to validate. This mitigation has not been independently tested. Configure your RADIUS clients to send Message-Authenticator, and use a long, random shared secret.
- **RADIUS transport:** RADIUS over UDP is not encrypted. Keep RADIUS traffic on a trusted network.
