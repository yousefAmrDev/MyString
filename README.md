# MyString Class

A custom implementation of a string manipulation library in C#. This project was built to deepen the understanding of how .NET handles character arrays, memory management, and string operations under the hood.

## Features
The `MyString` class provides a wide range of utility methods, including:
- **Core Operations**: `Equals`, `CompareTo`, `Insert`, `Remove`.
- **Search & Validation**: `SearchFor`, `Contains`, `StartWith`, `EndWith`.
- **Formatting**: `PadLeft`, `PadRight`, `Normalize`, `ToTitleCase`.
- **String Parsing**: `GetWords`, `SplitLines`, `SplitByLength`, `CountOccurrence`.

## Engineering Highlights
This implementation focuses on **Clean Code** principles and **Performance Optimization**:
- **Memory Efficiency**: Replaced manual `for` loops with `Array.Copy` and `Array.Fill` for block-memory operations.
- **Performance**: Utilized `StringBuilder` for concatenation and parsing tasks to minimize garbage collection and memory overhead.
- **Robustness**: Implemented strict fail-fast validation and null-checks to ensure stability and prevent runtime exceptions.
- **Code Reusability**: Designed complex methods (e.g., `ReplaceSubString`) by composing fundamental operations, adhering to the DRY (Don't Repeat Yourself) principle.

## Technical Skills Demonstrated
- Array manipulation and memory management.
- Algorithmic thinking and edge-case handling.
- C# standard library patterns and `System` namespace utilization.

## Contributions
This project is part of a continuous learning process to master C# internals. Feedback and code reviews are welcome!

---
*Built with passion for backend engineering.*
