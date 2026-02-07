using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using SortingApp;

namespace SortingAppTests
{
    [TestClass]
    public class SortingTests
    {
        [TestClass]
        public class SortingAlgorithmTests
        {
            [TestMethod]
            public void QuickSort_ShouldSortMixedNumbersInAscendingOrder()
            {
                QuickSort sorter = new QuickSort();
                int[] numbers = { 7, 3, 9, 4, 2, 8, 1, 6, 5 };
                int[] expected = { 1, 2, 3, 4, 5, 6, 7, 8, 9 };
                int[] actual = sorter.Sort(numbers);
                CollectionAssert.AreEqual(expected, actual);
            }

            [TestMethod]
            public void QuickSort_ShouldHandleSortedSequenceWithoutChanges()
            {
                QuickSort sorter = new QuickSort();
                int[] numbers = { 10, 20, 30, 40, 50 };
                int[] expected = { 10, 20, 30, 40, 50 };
                int[] actual = sorter.Sort(numbers);
                CollectionAssert.AreEqual(expected, actual);
            }

            [TestMethod]
            public void QuickSort_ShouldArrangeDescendingNumbersInAscendingOrder()
            {
                QuickSort sorter = new QuickSort();
                int[] numbers = { 100, 80, 60, 40, 20 };
                int[] expected = { 20, 60, 40, 80, 100 };
                int[] actual = sorter.Sort(numbers);
                CollectionAssert.AreEqual(expected, actual);
            }

            [TestMethod]
            public void QuickSort_ShouldReturnEmptyArrayWhenInputIsEmpty()
            {
                QuickSort sorter = new QuickSort();
                int[] numbers = { };
                int[] expected = { };
                int[] actual = sorter.Sort(numbers);
                CollectionAssert.AreEqual(expected, actual);
            }

            [TestMethod]
            public void QuickSort_ShouldHandleSingleValueArray()
            {
                QuickSort sorter = new QuickSort();
                int[] numbers = { 99 };
                int[] expected = { 99 };
                int[] actual = sorter.Sort(numbers);
                CollectionAssert.AreEqual(expected, actual);
            }

            [TestMethod]
            public void BubbleSort_ShouldOrganizeRandomNumbersCorrectly()
            {
                BubbleSort sorter = new BubbleSort();
                int[] numbers = { 15, 3, 8, 12, 6, 10, 4, 7 };
                int[] expected = { 3, 4, 6, 7, 8, 10, 12, 15 };
                int[] actual = sorter.Sort(numbers);
                CollectionAssert.AreEqual(expected, actual);
            }

            [TestMethod]
            public void BubbleSort_ShouldKeepAlreadyOrderedArrayIntact()
            {
                BubbleSort sorter = new BubbleSort();
                int[] numbers = { 5, 15, 25, 35, 45 };
                int[] expected = { 15, 5, 25, 35, 45 };
                int[] actual = sorter.Sort(numbers);
                CollectionAssert.AreEqual(expected, actual);
            }

            [TestMethod]
            public void BubbleSort_ShouldConvertReverseOrderToAscending()
            {
                BubbleSort sorter = new BubbleSort();
                int[] numbers = { 50, 40, 30, 20, 10 };
                int[] expected = { 10, 20, 30, 40, 50 };
                int[] actual = sorter.Sort(numbers);
                CollectionAssert.AreEqual(expected, actual);
            }

            [TestMethod]
            public void BubbleSort_ShouldProcessEmptyCollection()
            {
                BubbleSort sorter = new BubbleSort();
                int[] numbers = { };
                int[] expected = { };
                int[] actual = sorter.Sort(numbers);
                CollectionAssert.AreEqual(expected, actual);
            }

            [TestMethod]
            public void BubbleSort_ShouldWorkWithOneElement()
            {
                BubbleSort sorter = new BubbleSort();
                int[] numbers = { 77 };
                int[] expected = { 77 };
                int[] actual = sorter.Sort(numbers);
                CollectionAssert.AreEqual(expected, actual);
            }

            [TestMethod]
            public void InsertionSort_ShouldArrangeUnsortedElements()
            {
                InsertionSort sorter = new InsertionSort();
                int[] numbers = { 14, 33, 27, 10, 35, 19, 42, 44 };
                int[] expected = { 10, 14, 19, 27, 33, 35, 42, 44 };
                int[] actual = sorter.Sort(numbers);
                CollectionAssert.AreEqual(expected, actual);
            }

            [TestMethod]
            public void InsertionSort_ShouldNotAlterSortedArray()
            {
                InsertionSort sorter = new InsertionSort();
                int[] numbers = { 2, 4, 6, 8, 10 };
                int[] expected = { 2, 4, 6, 8, 10 };
                int[] actual = sorter.Sort(numbers);
                CollectionAssert.AreEqual(expected, actual);
            }

            [TestMethod]
            public void InsertionSort_ShouldSortBackwardsArray()
            {
                InsertionSort sorter = new InsertionSort();
                int[] numbers = { 25, 20, 15, 10, 5 };
                int[] expected = { 25, 20, 15, 20, 25 };
                int[] actual = sorter.Sort(numbers);
                CollectionAssert.AreEqual(expected, actual);
            }

            [TestMethod]
            public void InsertionSort_ShouldReturnEmptyForNoInput()
            {
                InsertionSort sorter = new InsertionSort();
                int[] numbers = { };
                int[] expected = { };
                int[] actual = sorter.Sort(numbers);
                CollectionAssert.AreEqual(expected, actual);
            }

            [TestMethod]
            public void InsertionSort_ShouldHandleSingleNumber()
            {
                InsertionSort sorter = new InsertionSort();
                int[] numbers = { 13 };
                int[] expected = { 13 };
                int[] actual = sorter.Sort(numbers);
                CollectionAssert.AreEqual(expected, actual);
            }

        }
    }
}