# FitnessActivity API

A basic C#/.NET backend practice project focusing on simple repository patterns and async database interactions.

## Overview
Built to practice database context injection, async/await operations, and simple DTO-to-Model mapping.

## What it does
* **Exercise Management:** Core functionality to add gym exercises to the tracking system.
* **Request Boundaries:** Implements `CreateExerciseDTO` to prevent the client from manually passing or tampering with database IDs.
* **Async Persistence:** Features an asynchronous service layer utilizing `SaveChangesAsync` to queue and commit records without blocking the application.

## Tech
* C# / .NET
* Entity Framework Core (PostgreSQL)
