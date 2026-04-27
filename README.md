> **Disclaimer:** This project is currently under development. The front-end interface is functional, but the core back-end logic and main features are **not yet operational**.

This is a personal project born from a specific need: managing the power state of multiple mechanical hard drives (HDDs) in a desktop environment. I currently manage five HDDs and wanted a way to control their spin-down cycles and prevent unnecessary "wakes" caused by background system processes.

Furthermore, this project serves as my first deep dive into the world of **C++** and systems-level programming, a language I have been eager to learn and master to expand my software engineering skills.

---

## About the Project

**DiskShield** is a Windows-based utility designed to give users granular control over their mechanical storage devices. In modern systems, background applications often ping secondary drives, causing them to spin up needlessly. This leads to increased power consumption, noise, and mechanical wear. 

The goal of DiskShield is to act as a "firewall" for your hard drives, allowing you to force spin-downs and monitor which processes are requesting disk access.

---

## Features (Planned & Current)

### Dashboard
* **Health Status**: Visual indicators showing the overall state of the disk management system.
* **Mechanical Drive Gauges**: Dynamic monitoring of active mechanical drives using custom circular gauges.
* **Global Toggle**: A master switch to enable or disable sleep policies across all drives instantly.

### Drive Configuration
* **Idle Timeout Control**: Manually adjust the number of minutes before a drive enters sleep mode.
* **Wake Blocking**: A toggle to prevent specific applications from "waking up" a drive from its stopped state.
* **Force Spin-Down**: A manual trigger to immediately stop a disk's rotation.

### Log Management
* **Process Tracking**: Detailed history of which process (e.g., Explorer, Anti-virus) requested access to which disk.
* **Action Filters**: Filter logs by "Allowed" or "Blocked" actions to audit system behavior.
* **Timestamped Events**: Comprehensive logging of state changes and target paths.

### Application Settings
* **Notification Modes**: Choose between subtle Toast notifications or mandatory Modal dialogs for wake alerts.
* **Log Rotation**: Automated management of log file sizes to prevent excessive storage usage.

---

## Tech Stack

* **UI Framework**: Avalonia UI and WinUI 3 (Multi-framework exploration).
* **Language**: C# (Current Front-end) and **C++** (Back-end/System Logic Integration).
* **Target Framework**: .NET 9.0 Windows.

---

## Roadmap

- [x] Modern UI Design and Navigation structure.
- [x] Page-based system (Dashboard, Config, Logs, Settings).
- [ ] Implement C++ core for Windows Power Management API integration.
- [ ] Real-time disk state detection.
- [ ] Process interception for wake request blocking.

---

*This project is for educational and personal use. Feel free to explore the UI structure while the engine is being built.*