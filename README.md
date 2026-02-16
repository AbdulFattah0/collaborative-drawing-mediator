# CollaborativeDrawingApp

A console-based collaborative drawing simulator built in C#.  
This project demonstrates the practical implementation of the Mediator, Observer, and Memento design patterns.

---

## Overview

Two users draw on a shared canvas.  
All actions are coordinated through a central mediator, and canvas state changes are broadcast to all users.

Supported commands:
- draw circle x y r
- draw rectangle x y w h
- draw line x1 y1 x2 y2
- undo
- redo
- exit

---

## Design Patterns Used

### Mediator
All commands are routed through a central `DrawingMediator`, preventing direct coupling between users and the canvas.

### Observer
Users subscribe to the canvas and receive updates whenever the canvas state changes.

### Memento
The entire canvas state is saved and restored to support undo and redo functionality.

---

## Features

- Multi-user console simulation
- Shared canvas state
- Real-time update notifications
- Undo / Redo using state snapshots
- Clean separation of responsibilities

---

## Technologies

- C#
- .NET
- Object-Oriented Programming
- Design Patterns
