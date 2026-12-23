# Lab 14 - Factory Design Pattern

Zahid Bin Naseer (25-ST-072), 3rd Semester Software Engineering Technology, Section B
Punjab Tianjin University of Technology, Lahore
Course: Software Modeling Technologies (Lab) - Sir Umar Hayat

## Objective
To implement the Factory design pattern: a factory class decides which notification object (Email or SMS) to create, so the main program does not create objects directly.

## How to Run
1. Open this folder in Visual Studio, or open a terminal in this folder.
2. Run the project:
   ```
   dotnet run
   ```

## Files
- `INotification.cs` - common interface
- `EmailNotification.cs`, `SmsNotification.cs` - concrete classes
- `NotificationFactory.cs` - creates the right object
- `Program.cs` - asks the factory for notifications

## Expected Output
```
Factory Design Pattern
Email sent: Your order #501 has been placed.
SMS sent: Your order #501 has been placed.
```
