using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Sharpfy.Run("word_frequency_counts_words", () =>
        {
            var freq = CollectionOps.WordFrequency("the cat sat on the mat");

            Sharpfy.AssertEq(freq["the"], 2, "the appears twice");
            Sharpfy.AssertEq(freq["cat"], 1, "cat appears once");
            Sharpfy.AssertEq(freq["sat"], 1, "sat appears once");
            Sharpfy.AssertEq(freq.Count, 5, "five distinct words");
        });

        Sharpfy.Run("word_frequency_case_insensitive", () =>
        {
            var freq = CollectionOps.WordFrequency("Hello hello HELLO");

            Sharpfy.AssertEq(freq["hello"], 3, "hello appears three times regardless of case");
            Sharpfy.AssertEq(freq.Count, 1, "one distinct word");
        });

        Sharpfy.Run("word_frequency_empty_string", () =>
        {
            var freq = CollectionOps.WordFrequency("");

            Sharpfy.AssertEq(freq.Count, 0, "empty string yields empty dictionary");
        });

        Sharpfy.Run("unique_values_removes_duplicates", () =>
        {
            var items = new List<int> { 1, 2, 2, 3, 3, 3 };

            HashSet<int> unique = CollectionOps.UniqueValues(items);

            Sharpfy.AssertEq(unique.Count, 3, "three unique values");
            Sharpfy.AssertTrue(unique.Contains(1), "contains 1");
            Sharpfy.AssertTrue(unique.Contains(2), "contains 2");
            Sharpfy.AssertTrue(unique.Contains(3), "contains 3");
        });

        Sharpfy.Run("merge_and_sort", () =>
        {
            var a = new List<int> { 5, 1, 3 };
            var b = new List<int> { 4, 2, 6 };

            List<int> result = CollectionOps.MergeAndSort(a, b);

            Sharpfy.AssertEq(result.Count, 6, "merged list has 6 elements");
            Sharpfy.AssertEq(result[0], 1, "first element is 1");
            Sharpfy.AssertEq(result[5], 6, "last element is 6");
        });

        Sharpfy.Run("merge_and_sort_empty_lists", () =>
        {
            var a = new List<int>();
            var b = new List<int> { 3, 1 };

            List<int> result = CollectionOps.MergeAndSort(a, b);

            Sharpfy.AssertEq(result.Count, 2, "merged list has 2 elements");
            Sharpfy.AssertEq(result[0], 1, "first element is 1");
        });

        Sharpfy.Run("group_by_length", () =>
        {
            string[] words = { "hi", "hey", "go", "run", "a" };

            var groups = CollectionOps.GroupByLength(words);

            Sharpfy.AssertEq(groups[1].Count, 1, "one word of length 1");
            Sharpfy.AssertEq(groups[2].Count, 2, "two words of length 2");
            Sharpfy.AssertEq(groups[3].Count, 2, "two words of length 3");
            Sharpfy.AssertTrue(groups[2].Contains("hi"), "length-2 group contains hi");
            Sharpfy.AssertTrue(groups[3].Contains("hey"), "length-3 group contains hey");
        });

        Sharpfy.Run("group_by_length_empty_array", () =>
        {
            string[] words = { };

            var groups = CollectionOps.GroupByLength(words);

            Sharpfy.AssertEq(groups.Count, 0, "empty array yields empty dictionary");
        });

        Sharpfy.Report();
    }
}
