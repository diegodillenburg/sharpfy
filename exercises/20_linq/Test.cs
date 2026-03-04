using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        Sharpfy.Run("top_students", () =>
        {
            var students = new List<(string Name, int Score)>
            {
                ("Alice", 85), ("Bob", 92), ("Carol", 78), ("Dave", 95), ("Eve", 88)
            };
            var top3 = LinqOps.TopStudents(students, 3);

            Sharpfy.AssertEq(top3.Count, 3, "returns 3 students");
            Sharpfy.AssertEq(top3[0], "Dave", "first is Dave (95)");
            Sharpfy.AssertEq(top3[1], "Bob", "second is Bob (92)");
            Sharpfy.AssertEq(top3[2], "Eve", "third is Eve (88)");
        });

        Sharpfy.Run("top_students_fewer_than_n", () =>
        {
            var students = new List<(string Name, int Score)>
            {
                ("Alice", 70), ("Bob", 90)
            };
            var top5 = LinqOps.TopStudents(students, 5);

            Sharpfy.AssertEq(top5.Count, 2, "returns all 2 when n > count");
            Sharpfy.AssertEq(top5[0], "Bob", "Bob is first");
        });

        Sharpfy.Run("word_lengths", () =>
        {
            var result = LinqOps.WordLengths("the quick fox");

            Sharpfy.AssertEq(result.Count, 3, "three words");
            Sharpfy.AssertEq(result["the"], 3, "'the' has length 3");
            Sharpfy.AssertEq(result["quick"], 5, "'quick' has length 5");
            Sharpfy.AssertEq(result["fox"], 3, "'fox' has length 3");
        });

        Sharpfy.Run("word_lengths_single_word", () =>
        {
            var result = LinqOps.WordLengths("hello");

            Sharpfy.AssertEq(result.Count, 1, "one word");
            Sharpfy.AssertEq(result["hello"], 5, "'hello' has length 5");
        });

        Sharpfy.Run("flatten_and_sort", () =>
        {
            int[][] jagged = { new[] { 3, 1 }, new[] { 4, 1, 5 }, new[] { 9, 2, 6 } };
            int[] result = LinqOps.FlattenAndSort(jagged);

            Sharpfy.AssertEq(result.Length, 8, "8 elements total");
            Sharpfy.AssertEq(result[0], 1, "first element is 1");
            Sharpfy.AssertEq(result[1], 1, "second element is 1");
            Sharpfy.AssertEq(result[7], 9, "last element is 9");
        });

        Sharpfy.Run("flatten_and_sort_empty", () =>
        {
            int[][] jagged = { new int[0], new int[0] };
            int[] result = LinqOps.FlattenAndSort(jagged);

            Sharpfy.AssertEq(result.Length, 0, "empty arrays flatten to empty");
        });

        Sharpfy.Run("group_by_first_letter", () =>
        {
            string[] words = { "apple", "avocado", "banana", "blueberry", "cherry" };
            var groups = LinqOps.GroupByFirstLetter(words);

            Sharpfy.AssertEq(groups.Count, 3, "three groups: a, b, c");
            Sharpfy.AssertEq(groups['a'].Length, 2, "two 'a' words");
            Sharpfy.AssertEq(groups['b'].Length, 2, "two 'b' words");
            Sharpfy.AssertEq(groups['c'].Length, 1, "one 'c' word");
            Sharpfy.AssertEq(groups['c'][0], "cherry", "cherry is the 'c' word");
        });

        Sharpfy.Run("group_by_first_letter_mixed_case", () =>
        {
            string[] words = { "Apple", "apricot", "Banana" };
            var groups = LinqOps.GroupByFirstLetter(words);

            Sharpfy.AssertEq(groups.Count, 2, "two groups: a, b");
            Sharpfy.AssertEq(groups['a'].Length, 2, "Apple and apricot grouped under 'a'");
            Sharpfy.AssertEq(groups['b'].Length, 1, "Banana grouped under 'b'");
        });

        Sharpfy.Report();
    }
}
