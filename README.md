# Hospital Emergency Room & Patient Management System

**Course:** Data Structures and Algorithms
**Instructor:** Dion Odessy A. Padua
**Output:** Major Course Output 1 (MCO 1): Applied Data Structures Programming Project
**Student:** _Your Full Name_ | _Section_

---

## Overview

A C# console application that simulates a hospital emergency room and outpatient workflow. Every core feature is powered by **custom-built Abstract Data Types (ADTs)** written from scratch. No built-in C# collection classes (`List<T>`, `Stack<T>`, `Queue<T>`, `Dictionary<TKey,TValue>`, etc.) are used. Only plain arrays and custom linked nodes are used internally.

The entire program lives in a single file: `Program.cs`.

## ADT-to-Hospital Mapping

| ADT | Hospital Use | Internal Structure |
|---|---|---|
| **Priority Queue** | Emergency triage ranking (Levels 1-3, critical first) | Binary min-heap, ties broken by arrival order |
| **Queue** | Outpatient consultation line (Levels 4-5) and pharmacy pickup line | Singly linked list (head and tail) |
| **Stack** | Doctor action log and medical record history (step-by-step undo) | Auto-resizing array with max capacity |
| **Set** | Registry of unique active contagions and unique doctor license IDs | Hash table with separate chaining |
| **Map** | Fast lookup of Patient ID to Medical Record | Hash table with separate chaining (explicit collision handling) |

## Features

- Register patients with automatic triage routing (Levels 1-3 go to the ER priority queue, Levels 4-5 go to the outpatient queue)
- Treat the most critical patient first, with first-come-first-served among equal levels
- Outpatient consultation flowing into a pharmacy pickup line
- Record medical procedures and **undo** them step by step (Stack / LIFO)
- Instant patient record lookup by ID (Map)
- Contagion registry and doctor license registry that reject duplicates (Set)
- Set operations demo: **Union, Intersection, Difference**
- Built-in **self-test suite** covering boundary conditions

## Project Structure

```
HospitalManagement/
├── README.md
├── .gitignore
└── MCO2ConsoleDSA/
    ├── MCO2ConsoleDSA.csproj
    └── Program.cs
```

`Program.cs` is organized into phases:

1. `CustomStack<T>`
2. `CustomQueue<T>`
3. `CustomPriorityQueue<T>`
4. `CustomSet<T>`
5. `CustomMap<TKey, TValue>`
6. Domain models (`Patient`, `MedicalAction`, `MedicalRecord`)
7. `HospitalSystem` (integrates all ADTs)
8. Console menu and sample data (`Program`)
9. Self-tests

## Requirements

- [.NET SDK 8.0](https://dotnet.microsoft.com/download) or later
- Git
- VS Code with the C# Dev Kit extension (recommended)

## How to Run

```bash
git clone https://github.com/abdullah-dimaporo/hospital-management-mco1-2.git
cd hospital-management-mco1-2/MCO2ConsoleDSA
dotnet build
dotnet run
```

## Quick Demo

1. Choose **12** to load sample data.
2. Choose **7** to view all waiting lines.
3. Choose **2** repeatedly and watch Level 1 patients get treated first.
4. Choose **8** and enter `P-0004` to see a medical record.
5. Choose **6** to undo the last action.
6. Choose **13** to run all ADT self-tests.

## Menu

| # | Option | ADT Used |
|---|---|---|
| 1 | Register new patient | Priority Queue / Queue / Map |
| 2 | Treat next emergency patient | Priority Queue |
| 3 | Call next outpatient | Queue |
| 4 | Pharmacy pickup | Queue |
| 5 | Record a medical procedure | Stack |
| 6 | Undo last action | Stack |
| 7 | View all waiting lines | All queues and Stack |
| 8 | Look up patient medical record | Map |
| 9 | Active contagion registry | Set |
| 10 | Register doctor license ID | Set |
| 11 | Set operations demo | Set |
| 12 | Load sample data | All |
| 13 | Run ADT self-tests | All |
| 0 | Exit | n/a |

## Time Complexity Summary

| ADT | Operation | Time |
|---|---|---|
| Stack | Push / Pop / Peek | O(1) (Push amortized due to resizing) |
| Queue | Enqueue / Dequeue / Peek | O(1) |
| Priority Queue | Enqueue / Dequeue | O(log n) |
| Priority Queue | Peek | O(1) |
| Set | Add / Contains / Remove | O(1) average, O(n) worst case |
| Set | Union / Intersection / Difference | O(n + m) average |
| Map | Put / Get / Remove | O(1) average, O(n) worst case |

## OOP and Encapsulation

- All internal arrays, nodes, and heaps are `private`.
- State is exposed only through public methods and properties.
- `ToArray()` and snapshot methods return **copies**, never references to internal structures.
- Boundary cases (stack underflow/overflow, empty queue, null input, invalid triage level) are handled with exceptions or safe return values.
- The action log capacity is checked **before** dequeuing, so a full log can never cause a lost patient.

## Version Control

Development follows small, progressive commits using conventional prefixes:

- `feat:` new functionality
- `fix:` bug fixes (tracked in the Debugging Log)
- `test:` test additions
- `docs:` documentation
- `chore:` setup and configuration