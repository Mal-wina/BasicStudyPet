
# StudyPet — MVC

StudyPet is a gamified learning platform designed to
encourage student engagement through interactive quizzes,
virtual pets, daily quests, achievements and a reward system.

Students complete learning modules, earn coins, grow their
virtual pets and track their academic progress.

Developed by a team of four IT students at OsloMet for the
Web Applications course (ITPE3200), autumn 2026.

This repository contains the ASP.NET Core MVC implementation,
using Razor views, Entity Framework Core and ASP.NET Core Identity.

## Live demo

[Try StudyPet MVC](https://studypet-mvc.runasp.net/)

### Demo account

Student access:

- Email: user@gmail.com
- Password: User@123

Administrator access is available upon request.

## Screenshots

### Dashboard

![Dashboard](screenshots/dashboard.webp)

### Application overview

| Login | Virtual pet |
| --- | --- |
| ![Login](screenshots/login.webp) | ![Virtual pet](screenshots/pets.webp) |

| Study modules | Interactive quizzes |
| --- | --- |
| ![Modules](screenshots/modules.webp) | ![Quizzes](screenshots/quizzes.webp) |

| Achievements | Leaderboard |
| --- | --- |
| ![Achievements](screenshots/achievements.webp) | ![Leaderboard](screenshots/leaderboard.webp) |

| Student profile | Admin interface |
| --- | --- |
| ![Profile](screenshots/profile.webp) | ![Admin](screenshots/adminview.webp) |



## Features

### Student functionality

- Interactive learning modules with multiple-choice quizzes
- Answer validation and feedback
- Virtual pet creation, feeding and growth
- Coin-based reward system
- Daily quests and rewards
- Study streak tracking
- Unlockable achievements with search and filtering
- Paginated leaderboard based on pet weight
- Student profiles and progress tracking
- Personalised dashboard

### Administration

- Module creation, editing and deletion
- Quiz question management
- Role-based access control
- Separate student and administrator interfaces

### Technical features

- User authentication and authorization
- CRUD operations
- Relational data modelling
- Client-side and server-side validation
- Responsive user interface


## My contributions

Contributed to both frontend and backend development
as part of a four-person development team.

### Backend development

- Development of controllers, entity models and ViewModels
  using C# and ASP.NET Core MVC.
- Development of daily quest logic and
  study streak tracking.
- Implementation of virtual pet CRUD operations,
  feeding mechanics and pet-related business logic.
- Dashboard data aggregation, including player statistics,
  module progress, pet information and leaderboard data.
- User registration and authentication using ASP.NET Core Identity.
- Role-based authorization for students and administrators.
- Input validation, nickname uniqueness checks and
  password validation.
- Troubleshooting database, authentication and application
  configuration issues.

### Frontend development

- Design and implementation of the application's
  fantasy-inspired visual identity.
- Development of Razor views using HTML, CSS and JavaScript.
- Implementation of shared layouts, sidebar navigation
  and dashboard components.
- Integration of backend functionality into user-facing views.
- Responsive design and mobile navigation.
- Accessibility and usability improvements.
- Performance and accessibility evaluation using Lighthouse.

### Deployment and collaboration

- Collaborative development and version control using
  Git and GitHub.
- Integration and debugging of application components.
- Deployment, configuration and testing of a publicly
  accessible application demo.

### Deployment and collaboration

- Collaborative development using Git and GitHub.
- Debugging and integration of application components.
- Deployment and configuration of a publicly
  accessible application demo.

## Technology stack

| Layer | Technologies |
| --- | --- |
| Framework | ASP.NET Core MVC, .NET 10 |
| Language | C# |
| Frontend | Razor, HTML, CSS, JavaScript |
| ORM | Entity Framework Core |
| Authentication | ASP.NET Core Identity |
| Architecture | Model-View-Controller |
| Version control | Git, GitHub |
| Deployment | MonsterASP.NET |
| Quality evaluation | Google Lighthouse |

## Architecture

The application follows the Model-View-Controller
architectural pattern, separating data, presentation
and request handling.

```mermaid
flowchart TD
    A[Browser] -->|HTTP Request| B[MVC Controllers]
    B --> C[Models and Application Logic]
    C --> D[Entity Framework Core]
    D --> E[(Database)]
    B --> F[Razor Views]
    F -->|HTML Response| A
```

- **Models:** Represent application entities and data.
- **Views:** Render the user interface using Razor.
- **Controllers:** Handle incoming requests, application
  logic and communication between models and views.
- **ViewModels:** Provide structured data to views
  without directly exposing database entities.

## Data modelling

Entity Framework Core is used to manage database access
and relationships between application entities.

The application demonstrates:

- Relational database modelling
- One-to-many and many-to-many relationships
- CRUD operations
- ViewModels
- Data validation

## Authentication and authorization

The application includes user authentication and
role-based authorization to distinguish between
regular users and administrators.

Protected functionality is restricted according
to the user's permissions.

## Getting started

### Prerequisites

- .NET 10 SDK
- A configured database connection

### Clone the repository

```bash
git clone https://github.com/Mal-wina/BasicStudyPet.git
```

### Run locally

Navigate to the application project directory and
configure the database connection.

```bash
dotnet restore
dotnet run
```

Open the local URL displayed in the terminal.

## SPA implementation

StudyPet was also implemented as a Single Page
Application using React and a separate ASP.NET Core
Web API.

[View the SPA implementation](https://github.com/Mal-wina/StudyPet)

## Project context

- Institution: OsloMet
- Course: ITPE3200 - Web Applications
- Semester: Autumn 2026
- Team size: 4

The project provided practical experience with MVC
architecture, server-side rendering, relational data
modelling, authentication, validation and collaborative
software development.

