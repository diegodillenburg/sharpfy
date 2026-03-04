# 05 — Control Flow

## Concept

Control flow directs execution through branches and loops. C# provides `if/else`, `switch`, ternary operators, `for`, `while`, and `foreach` to express decisions and repetition. Mastering these is essential before tackling more complex patterns.

## Tasks

1. `FizzBuzz(int n)` — Return `"Fizz"` for multiples of 3, `"Buzz"` for multiples of 5, `"FizzBuzz"` for multiples of both, or the number as a string.
2. `Grade(int score)` — Return a letter grade: `'A'` for 90+, `'B'` for 80+, `'C'` for 70+, `'D'` for 60+, `'F'` below 60. Throw `ArgumentOutOfRangeException` for scores outside 0-100.
3. `Fibonacci(int n)` — Return the nth Fibonacci number (0-indexed: F(0)=0, F(1)=1, F(2)=1, ...). Throw `ArgumentOutOfRangeException` for negative input.
4. `IsPalindrome(string s)` — Return `true` if the string reads the same forwards and backwards, case-insensitive.

## Key Ideas

- `if/else if/else` chains for multi-way branching
- `switch` statements and switch expressions as alternatives to long `if` chains
- The ternary operator `condition ? a : b` for inline decisions
- `for` loops for counted iteration; `while` for condition-based loops
- The modulo operator `%` for divisibility checks
- String comparison with case-insensitive options

## Hints

- FizzBuzz: Check the "both" case first, or combine the results.
- Grade: A `switch` expression with relational patterns (`>= 90`) is clean, but `if/else` works too.
- Fibonacci: An iterative approach with two running variables avoids recursion overhead.
- IsPalindrome: `ToLower()` normalizes case. Compare characters from both ends moving inward, or reverse the string.

## References

- [Selection statements](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/statements/selection-statements)
- [Iteration statements](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/statements/iteration-statements)
- [Patterns](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/operators/patterns)
