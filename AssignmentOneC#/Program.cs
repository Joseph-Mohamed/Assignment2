using System;
using System.Collections;
using System.Collections.Generic;

namespace AssignmentOne
{
    internal class Program
    {
        //task!
        #region SumArrList
        public static int SumArrList(ArrayList arrayList)
        {
            int sum = 0;
            if (arrayList is not null && arrayList.Count > 0)
            {
                for (int i = 0; i < arrayList.Count; i++)
                {
                    sum += (int?)arrayList[i] ?? 0;//Object ==> int : unboxing 
                }
            }
            return sum;
        }
        #endregion
        #region SumList
        public static int SumList(List<int> list)
        {
            int sum = 0;
            if (list is not null && list.Count > 0)
            {
                for (int i = 0; i < list.Count; i++)
                {
                    sum += list[i];
                }
            }
            return sum;
        }
        #endregion


        //Q2!
        static void ReverseQueue<T>(Queue<T> queue)
        {
            Stack<T> stack = new Stack<T>();

            
            while (queue.Count > 0)
            {
                stack.Push(queue.Dequeue());
            }

           
            while (stack.Count > 0)
            {
                queue.Enqueue(stack.Pop());
            }
        }


        //Q3!
        static bool IsBalanced(string input)
        {
            Stack<char> stack = new Stack<char>();

            foreach (char ch in input)
            {
                
                if (ch == '(' || ch == '{' || ch == '[')
                {
                    stack.Push(ch);
                }
                
                else if (ch == ')' || ch == '}' || ch == ']')
                {
                    
                    if (stack.Count == 0)
                        return false;

                    char top = stack.Pop();

                   
                    if ((ch == ')' && top != '(') ||
                        (ch == '}' && top != '{') ||
                        (ch == ']' && top != '['))
                    {
                        return false;
                    }
                }
            }

            
            return stack.Count == 0;
        }


        //Q5!
        static void SearchInStack(Stack<int> stack, int target)
        {
            int count = 0;
            bool found = false;
            foreach (var item in stack)
            {
                count++;
                if (item == target)
                {
                    found = true;
                    break;
                }
            }
            if (found)
            {
                Console.WriteLine($"Target was found successfully and the count = {count}");
            }
            else
            {
                Console.WriteLine("Target was not found");
            }
        }


        //Q6!
        static Queue<int>? ReverseFirstKElements(Queue<int> queue, int k)
        {
            if (queue == null || k <= 0 || k > queue.Count)
                return queue;

            List<int> tempList = new List<int>();

            
            for (int i = 0; i < k; i++)
            {
                tempList.Add(queue.Dequeue());
            }

           
            tempList.Reverse();

            
            foreach (var item in tempList)
            {
                queue.Enqueue(item);
            }

           
            int remaining = queue.Count - (queue.Count - k); 
            for (int i = 0; i < queue.Count - k; i++)
            {
                queue.Enqueue(queue.Dequeue());
            }

            return queue;
        }


        static void Main(string[] args)
        {

            //task!
            #region 0-Create an ArrayList and add the following prices: 100, 200, 150
            // Create a List<int> and add the same prices: 100, 200, 150
            //Print both collections
            //Make the SumArrList() and SumList() methods to calculate the total for each collection
            //Print the total for each collection
            //ArrayList pricesArrayList = new ArrayList() { 100, 200, 150 };
            //List<int> pricesList = new List<int>() { 100, 200, 150 };
            //int totalArrayList = SumArrList(pricesArrayList);
            //int totalList = SumList(pricesList);
            //Console.WriteLine($"ArrayList Prices: {totalArrayList}");
            //Console.WriteLine($"List<int> Prices: {totalList}");


            #endregion


            //Q1!
            #region 1- You are given a list of integers. Your task is to find and return a new list containing only the even numbers from the given list
            //List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            // List<int> evenNumbers = numbers.Where(n => n % 2 == 0).ToList();
            // Console.WriteLine("Even Numbers: " + string.Join(", ", evenNumbers));
            #endregion


            //Q2!
            #region 2 - Given a Queue, implement a function to reverse the elements of a queue using a stack.
            //Queue<int> queue = new Queue <int>();
            //queue.Enqueue(1);
            //queue.Enqueue(2);
            //queue.Enqueue(3);
            //queue.Enqueue(4);
            //queue.Enqueue(5);

            //Console.WriteLine("Original Queue:");
            //foreach (int i in queue)
            //{
            //    Console.Write($"{i}");
            //}

            //ReverseQueue<int>(queue);

            //Console.WriteLine("\nReversed Queue:");
            //foreach (int i in queue)
            //{
            //    Console.Write($"{i}");
            //}
            #endregion


            //Q3!
            #region 3-Given a Stack, implement a function to check if a string of parentheses is balanced using a stack.
            //string input = "[()]{}"; 
            //bool result = IsBalanced(input);
            //Console.WriteLine(result ? "Balanced" : "Not Balanced");



            #endregion



            //Q4!
            #region 4- Implement a queue that can hold different data types. And insert the following data:
            //Queue queue = new Queue();
            //queue.Enqueue(1);
            //queue.Enqueue("Apple");
            //queue.Enqueue(5.28);
            //foreach (var item in queue)
            //{
            //    Console.WriteLine(item);
            //}


            #endregion



            //Q5!
            #region 5-Create a function that pushes a series of integers onto a stack. Then, search for a target integer in the stack. If the target is found, print a message indicating that the target was found how many elements were checked before finding the target (“Target was found successfully and the count = 5”). If the target is not found, print a message indicating that the target was not found(“Target was not found”).Note : take the target as input from the user

            //Stack<int> stack = new Stack<int>();
            //stack.Push(1);
            //stack.Push(2);
            //stack.Push(3);
            //stack.Push(4);
            //stack.Push(5);
            //Console.Write("Enter the target number to search in the stack: ");
            //int target = Convert.ToInt32(Console.ReadLine());
            //SearchInStack(stack, target);

            #endregion


            //Q6!
            #region 6-Given a queue reverse first K elements of a queue, keeping the remaining elements in the same order 
            // Ex:
            // Input:
            // [1, 2, 3, 4, 5]
            //K = 3
            //Output
            //[3, 2, 1, 4, 5]

            //Queue<int> queue = new Queue<int>();
            //queue.Enqueue(1);
            //queue.Enqueue(2);
            //queue.Enqueue(3);
            //queue.Enqueue(4);
            //queue.Enqueue(5);

            //int k = 3;

            //Queue<int>? result = ReverseFirstKElements(queue, k);

            //Console.WriteLine("Output:");
            //foreach (var item in result)
            //{
            //    Console.Write(item + " ");
            //}









            #endregion



            //Q7!
            #region 7-Given an array of integers, check if the array contains any duplicates.
            //List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 1 };
            //HashSet<int> uniqueNumbers = new HashSet<int>();
            //bool? hasDuplicates = false;
            //foreach (int number in numbers)
            //{
            //    if (!uniqueNumbers.Add(number))
            //    {
            //        hasDuplicates = true;
            //        break;
            //    }
            //}
            //if (hasDuplicates == true)
            //{
            //    Console.WriteLine("The array contains duplicates.");
            //}
            //else
            //{
            //    Console.WriteLine("The array does not contain duplicates.");
            //}

            #endregion




            //Q8!
            #region 8-Given an array of integers from 1 to N with some numbers missing, find the missing numbers
            //List<int> numbers = new List<int> { 1, 2, 4, 6, 7 };
            //int n = 7; 
            //HashSet<int> numberSet = new HashSet<int>(numbers);
            //List<int> missingNumbers = new List<int>();
            //for (int i = 1; i <= n; i++)
            //{
            //    if (!numberSet.Contains(i))
            //    {
            //        missingNumbers.Add(i);
            //    }
            //}
            
            //foreach(int missing in missingNumbers)
            //{
            //    Console.WriteLine($"Missing number: {missing}");
            //}

            #endregion


        }
    }
}
