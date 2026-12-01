# mtech_Chatbot 

A desktop chatbot application built with **C# and WPF (.NET Framework)** that combines a conversational assistant with task management and an interactive quiz. The chatbot responds to user input, greets the user by name with a personalised voice greeting, manages tasks, and runs a scored quiz — all backed by a SQL database.

---

## Project Overview

MechTech Chatbot is a WPF desktop application developed as part of a programming module. It demonstrates desktop UI development with XAML, event-driven programming, modular class design, database connectivity, and an ML/response-based chatbot engine. The application is organised into separate classes for chat responses, training, tasks, quiz handling, and user management, with a SQL script provided for database setup.

---

## Features

- **Conversational chatbot** – Responds to user input using a response engine (`respond.cs`) supported by a training component (`training.cs`).
- **Personalised voice greeting** – Greets the user by name with an audio greeting (`greet.wav`, `voice_greeting.cs`).
- **User name capture** – Captures and stores the user's name for personalised interaction (`user_name.cs`).
- **Task management** – Add, view, and manage tasks (`tasks.cs`).
- **Interactive quiz** – Loads quiz questions and tracks the user's score (`Question_in_quiz.cs`, `Quiz_Question_Load.cs`).
- **SQL database integration** – Persistent storage via SQL Server (`SQLQuery2.sql`).
- **Custom WPF interface** – Styled desktop UI with logo branding (`MainWindow.xaml`, `logo.png`).

---

## Technologies Used

- **Language:** C#
- **Framework:** WPF (Windows Presentation Foundation), .NET Framework
- **UI Markup:** XAML
- **Database:** SQL Server (setup script: `SQLQuery2.sql`)
- **Packages:** NuGet (`packages.config`)
- **IDE:** Visual Studio 2022 (solution: `mtech_Chatbot.slnx`)
- **Version Control:** Git / GitHub

> **Note:** If your chatbot uses **ML.NET** specifically (rather than rule-based/keyword response matching), update the "Technologies Used" and "Chatbot Engine" sections accordingly.

---

## File Structure

```
mtech_Chatbot/
├── App.xaml                  # Application definition and shared resources
├── App.xaml.cs               # Application startup logic
├── MainWindow.xaml           # Main WPF interface (UI layout)
├── MainWindow.xaml.cs        # UI logic and event handlers
├── respond.cs                # Chatbot response generation
├── training.cs               # Chatbot training / pattern data
├── user_name.cs              # User name capture and storage
├── voice_greeting.cs         # Audio greeting functionality
├── tasks.cs                  # Task management logic
├── Question_in_quiz.cs       # Quiz question model
├── Quiz_Question_Load.cs     # Quiz loading and scoring
├── SQLQuery2.sql             # Database creation / setup script
├── greet.wav                 # Voice greeting audio file
├── logo.png                  # Application logo
├── App.config                # Application configuration (incl. connection string)
├── packages.config           # NuGet package references
├── mtech_Chatbot.csproj      # Project file
├── mtech_Chatbot.slnx        # Solution file
├── .gitignore
├── .gitattributes
└── README.md
```

---

## How to Run

### Prerequisites
- **Visual Studio 2022** with the **.NET desktop development** workload installed.
- **SQL Server** (Express or LocalDB) for the database.
- Windows operating system (WPF is Windows-only).

### Step 1: Clone the Repository
```bash
git clone <your-repository-url>
```

### Step 2: Set Up the Database
1. Open **SQL Server Management Studio (SSMS)**.
2. Open and execute **`SQLQuery2.sql`** to create the required database and tables.
3. Open **`App.config`** and verify/update the connection string to match your SQL Server instance.

### Step 3: Open and Build the Solution
1. Open **`mtech_Chatbot.slnx`** in Visual Studio 2022.
2. Allow NuGet to restore packages (referenced in `packages.config`).
3. Build the solution (**Build → Build Solution**, or `Ctrl+Shift+B`).

### Step 4: Run the Application
1. Press **F5** (or click **Start**) to run.
2. The WPF window will open and the chatbot will greet you.

---

## How to Use

1. **Launch the app** – The chatbot plays a voice greeting and welcomes you.
2. **Enter your name** – Personalises the conversation.
3. **Chat** – Type messages in the input field; the chatbot responds based on its response engine.
4. **Manage tasks** – Use the task section to add and view your tasks.
5. **Take the quiz** – Start the quiz, answer the questions, and view your score at the end.

> Adjust this section to match the exact buttons, tabs, or menu items in your `MainWindow.xaml`.

---

## Example Interaction

```
Chatbot: Hello! Welcome to MechTech. What is your name?
User:    Thato
Chatbot: Nice to meet you, Thato! How can I help you today?
User:    add task
Chatbot: Please enter the task description.
User:    Finish RaceDay API testing
Chatbot: Task added successfully.
```

---

## Database Setup

The `SQLQuery2.sql` script creates the database schema required by the application. Typical tables may include:

- **Users** – stores user names and details.
- **Tasks** – stores task descriptions and status.
- **QuizQuestions** – stores quiz questions, options, and correct answers.
- **ChatHistory** *(optional)* – stores conversation logs.

Ensure the connection string in `App.config` points to the correct server and database before running.

---

## Learning Outcomes

This project demonstrates:

- Desktop application development with **WPF and XAML**
- Event-driven programming in **C#**
- Modular code organisation (separate classes for responses, tasks, quiz, and user handling)
- Chatbot response logic and training data handling
- **SQL database** integration and query execution
- Working with **audio files** and **image assets** in a desktop app
- Configuration management via `App.config`
- Version control with **Git/GitHub**

---

## Limitations

- **Windows-only** – WPF applications do not run on macOS or Linux.
- **Rule/pattern-based responses** – the chatbot's understanding is limited to the patterns in its training data; it is not a general-purpose AI.
- **Local database** – requires a configured SQL Server instance; not deployed to the cloud.
- **Not containerised** – runs locally via Visual Studio.

---

## Future Improvements

- Integrate **ML.NET** or an LLM API for more natural, context-aware conversations.
- Add **speech-to-text** so users can talk to the chatbot, not just type.
- Move the database to **Azure SQL** or another cloud service for remote access.
- Add **user authentication** and persistent chat history per user.
- Expand the quiz with categories, difficulty levels, and leaderboards.
- Publish as an installer (MSIX) for easier distribution.

---

## Author

- **Student Name:** Thato Maleka
- **Student Number:** ST10483413
- **Year:** 2025

---

## License

This project was developed for academic purposes.  
© 2025 Thato Maleka. All rights reserved.

---

### Items to Confirm Before Publishing
1. **Chatbot engine:** confirm whether it uses ML.NET or rule-based matching, and update the description accordingly.
2. **Database tables:** list the actual tables created in `SQLQuery2.sql` (I inferred common ones).
3. **Usage instructions:** match the buttons/tabs in your `MainWindow.xaml`.
4. **Repository URL:** replace `<your-repository-url>` with your actual GitHub link.
