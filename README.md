# Student Course Registration System

Self-Learning Activity - ASP.NET Core MVC (.NET Technologies, 01CE1523)
Marwadi University - B.E. Semester V, Division EC2 (Batch B)

A small ASP.NET Core MVC application: register students for courses, list
all registered students, and view a student's details. Validation uses Data
Annotations with `ModelState.IsValid`; data is kept in an in-memory list
(no database).

## Run

```bash
dotnet run
```

Then open the localhost URL shown in the terminal (e.g. http://localhost:5000).

## Pages

- `/` - Home page
- `/Student` - Registered students list
- `/Student/Create` - Registration form (with validation)
- `/Student/Details/{id}` - Student details
