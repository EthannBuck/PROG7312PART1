# Municipality Help System

## Overview

The **Municipality Help System** is a Windows Forms application built using **C#** and **.NET Framework**, designed to streamline the process of reporting municipal issues, tracking service requests, and providing community announcements. The system provides an intuitive user interface for citizens to report issues with optional media attachments, while maintaining a structured backend for storing and categorizing issues.

---

## Features

### User-Facing Features
- **Report Issues:** Users can submit issues with details such as location, category, description, and attach images/videos.
- **Progress Tracking:** Visual feedback on the number of issues submitted via a progress bar.
- **Welcome Dashboard:** A friendly welcome screen with announcements and instructions for first-time users.
- **Category Selection:** Issues can be categorized (Roads, Water, Electricity, Sanitation, Other), with categories dynamically loaded from the system repository.

### Admin/Backend Features
- **Custom Data Structures:** Issues are managed using linked lists, queues, and a binary search tree (BST) for efficient categorization and retrieval.
- **Repository Management:** Centralized static repository maintains all issues and handles insertion into relevant data structures.
- **Queue Handling:** FIFO queue ensures pending issues are tracked in order of submission.
- **Category Indexing:** BST keyed by category enables fast lookup and retrieval of issues per category.

---

## Architecture

The system follows a **modular design** with separation of concerns:

1. **Forms/UI Layer**
   - `Form1` – Main application form with navigation and welcome dashboard.
   - `ReportIssueForm` – Dedicated form for submitting new issues.

2. **Models**
   - `IssueReport` – Represents a single issue with properties for location, category, description, media path, and timestamp.

3. **Data Structures**
   - `IssueLinkedList` – Custom linked list for storing all issues.
   - `IssueQueue` – FIFO queue for pending issues.
   - `CategoryIndexBST` – BST keyed by category containing linked list buckets for categorized issues.

4. **Repository**
   - `IssueRepository` – Static class that manages all issues and maintains the data structures.

---

## Installation & Requirements

- **Requirements:**
  - Windows OS
  - Visual Studio 2022 or later
  - .NET Framework 4.7.2 or higher

- **Setup:**
  1. Clone or download the repository.
  2. Open the solution (`.sln`) file in Visual Studio.
  3. Build the solution to restore dependencies.
  4. Run the application by pressing `F5` or selecting **Start Debugging**.

---

## Usage

1. **Launch the application** to see the welcome screen.
2. **Navigate to "Report an Issue"** using the left-side navigation panel.
3. **Fill out the issue form** with location, category, description, and optionally attach media.
4. **Submit the issue** to store it in the system repository.
5. **Progress bar** updates according to the total number of submitted issues.

> **Note:** "Events and Announcements" and "Service Request Status" sections are currently placeholders for future implementation.

---

## Contributing

Contributions are welcome! To contribute:

1. Fork the repository.
2. Create a feature branch (`git checkout -b feature/new-feature`).
3. Commit changes (`git commit -m "Add new feature"`).
4. Push to the branch (`git push origin feature/new-feature`).
5. Open a pull request.

---

## License

This project is licensed under the **MIT License**. See [LICENSE](LICENSE) for details.

---

## Author

**Ethan Buck**  
Computer Application Development Student  
Email: ST10250745@vcconnect.edu.za
