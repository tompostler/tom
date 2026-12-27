# chart-system-stats

`tom chart-system-stats <data-dir> --collect` writes one data file with the current uptime, memory and disk usage.
Run it on a schedule, then run the command without `--collect` to chart everything in the directory.
Without a `<data-dir>`, `--collect` writes the same single line of JSON to stdout, which is the quickest way to check what a machine reports.
`--merge` combines the single-line data files into one `.jsonl` file, which charts the same way.

## Why the command collects its own data

Before v7.0, `--script` printed a PowerShell script to install as a scheduled task.
The script used `Get-CimInstance` and `Get-WmiObject`, which PowerShell does not have on Linux.
A Linux version would have been a second collector to maintain, and any machine that can run `tom` can collect without a script.
The data format did not change, so files from the script still chart alongside new ones.

## Scheduling

The data directory must already exist, so a missing mount is an error instead of a new directory on the wrong disk.

### Linux

```cron
DOTNET_ROOT=/home/<user>/.dotnet
*/5 * * * * $HOME/.dotnet/tools/tom chart-system-stats /path/to/data --collect > /dev/null
```

Cron does not read your shell profile.
Without `DOTNET_ROOT`, `tom` fails with "You must install .NET" when .NET is installed in the home directory.
Cron also does not expand variables on the `DOTNET_ROOT` line, so write out the full path there.

To grow one file instead of writing a file per sample, leave out the data directory and append stdout:

```cron
*/5 * * * * $HOME/.dotnet/tools/tom chart-system-stats --collect >> /path/to/data/<host>.jsonl
```

That file charts as it is, and `--merge` skips it because it has more than one line.
Don't leave out the data directory while keeping `> /dev/null`, because that discards every sample without an error.

### Windows

Point the scheduled task at the tool, in place of PowerShell and the script:

```
Program:   %USERPROFILE%\.dotnet\tools\tom.exe
Arguments: chart-system-stats Z:\system-stats\data --collect
```

### Version check

Every `tom` command checks for a newer version first, and that applies to scheduled runs too.
The update notice goes to stderr, so cron mails it on every run if the machine can send mail.
The check downloads at most once a day when it succeeds, but retries on every run when it fails, which can delay the sample on a machine with no network.

## What is collected

- **Uptime** comes from the OS and not `Environment.TickCount64`, because on Windows that includes time asleep on .NET 10 but not on .NET 11.
- **Memory** on Linux is `MemTotal - MemAvailable`, because subtracting `MemFree` would count the page cache as used.
- **Disks** on Windows are named by volume label, or by drive letter when the label is blank or already taken.
  The names are the chart series, so renaming a volume starts a new series.
- **Disks** on Linux are named by mount point.
  A numeric suffix still groups them, so `/mnt/jbod1` and `/mnt/jbod2` also get a `/mnt/jbod#` total.

### Which Linux mounts count as disks

`DriveInfo.GetDrives()` returns every mount on Linux, and its `DriveType` reports snaps and `efivarfs` as fixed disks, so it cannot be used as the filter.
Instead, the command reads `/proc/mounts` and keeps mounts whose device is under `/dev/`, except loop devices and anything under `/boot`.
It keeps only the first mount of each device, because a bind mount would count the same disk twice.

This leaves out ZFS, mergerfs and network mounts, whose device is not a `/dev/` path.
Add them to the filter in `GetLinuxDiskMountPoints` when a machine needs them.
