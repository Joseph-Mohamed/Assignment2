using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;



namespace Demo
{
    internal class Program
    {
        //V1
        #region SumArrList
        public static int SumArrList (ArrayList arrayList)
        {
            int sum = 0;
            if (arrayList is not null && arrayList.Count > 0)
            {
                for (int i=0; i < arrayList.Count; i++)
                {
                    sum += (int?)arrayList[i] ?? 0;//Object ==> int : unboxing 
                }
            }
            return sum;
        }
        #endregion


        //V2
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


        static void Main(string[] args)
        {
            //V1
            #region Intro to Collections

            #endregion

            #region ArrayList
            ArrayList arrayList = new ArrayList();
            //Array of objects with length 0
            //ArrayList ==> internally is a array of objects
            //Console.WriteLine($"Capacity ==> {arrayList.Capacity}, Count ==> {arrayList.Count}");
            //Count ==> number of elements that the arraylist actually hold
            //Capacity ==> number of elements that the arraylist can hold 
            //arrayList.Add(1);
            //Array of objects with length 4 [default capacity]
            //Console.WriteLine($"Capacity ==> {arrayList.Capacity}, Count ==> {arrayList.Count}");
            //arrayList.Add(2);
            //Console.WriteLine($"Capacity ==> {arrayList.Capacity}, Count ==> {arrayList.Count}");
            //arrayList.AddRange(new int [] { 3, 4 });
            //Console.WriteLine($"Capacity ==> {arrayList.Capacity}, Count ==> {arrayList.Count}");
            //arrayList.Add(5);
            //Console.WriteLine($"Capacity ==> {arrayList.Capacity}, Count ==> {arrayList.Count}");//new capacity  = old capacity * 2 

            //******Add elements



            //******Trim
            //arrayList.TrimToSize();//Capacity = Count
            //Console.WriteLine($"Capacity ==> {arrayList.Capacity}, Count ==> {arrayList.Count}");//new capacity  = old capacity * 2 
            //Copy elements to a new array of object with size 5
            //arrayList.Add(6);
            //Console.WriteLine($"Capacity ==> {arrayList.Capacity}, Count ==> {arrayList.Count}");//new capacity  = old capacity * 2 

            //Console.WriteLine();

            //foreach (int i in arrayList)
            //{

            //    Console.WriteLine($"{i}");
            //}
            //*******Remove
            ////arrayList.Remove(5);
            ////arrayList.RemoveAt(4);
            //arrayList.RemoveRange(0, 1);
            //Console.WriteLine($"\nCapacity ==> {arrayList.Capacity}, Count ==> {arrayList.Count}");//new capacity  = old capacity * 2 


            //Console.WriteLine();

            //foreach (int i in arrayList)
            //{

            //    Console.WriteLine($"{i}");
            //}

            //*****Index
            //int? firstElement = (int?) arrayList[0];//Unboxing [getdata]
            //Console.WriteLine();
            //Console.WriteLine(firstElement);
            //ArrayList[5] = 20; //Indexer can't set data
            //arrayList[2] = 200;
            //arrayList.Insert(0,1000);
            //arrayList.Insert(7,1000);
            //arrayList.InsertRange(0, new int[] {1000, 2000});
            //Console.WriteLine($"After change");
            //foreach (int i in arrayList)
            //{

            //    Console.WriteLine($"{i}");
            //    Console.WriteLine($"\nCapacity ==> {arrayList.Capacity}, Count ==> {arrayList.Count}");

            //}


            //for (int i = 0; i < arrayList.Count; i++) {
            //    Console.WriteLine($"{arrayList[i]}");

            //}

            //*******Contains
            //bool flag = arrayList.Contains(4);
            //Console.WriteLine();
            //Console.WriteLine($"flag : {flag}");


            //******Constructors
            arrayList = new ArrayList() ; //Empty array of objects [size 0]
            //Console.WriteLine($"Capacity : {arrayList.Capacity}, Count : {arrayList.Count}");
            arrayList.Add(1);
            arrayList.Add(2);
            arrayList.Add(3);
            arrayList.Add(4);
            arrayList.Add(5);
            arrayList.Add("Mariam");// Compiler will not enforce type safety


            //foreach (int i in arrayList)
            //    Console.WriteLine($"{i}");





            //foreach (int i in arrayList)
            //{

            //    Console.WriteLine($"{i}");
            //}




            //arrayList = new ArrayList(new int[] {1,2,3,4,5});
            //arrayList = new ArrayList(100);
            //Set capacity with length of array , add elements
            //Console.WriteLine($"Capacity ==> {arrayList.Capacity}");

            //******SumArrayList
            //int result = SumArrList(arrayList);
            //Console.WriteLine($"Sum of arrayList = {result}");

            #endregion

            //V2
            #region List
            List<int> list = new List<int>();
            //List ==> array with length 0
            Console.WriteLine($"Capacity : {list.Capacity} , Count : {list.Count}");

            list.Add(1);
            //list.AddRange(new int[] {2,3,4});
            //list.AddRange(2,3,4);
            list.AddRange([2,3,4]);
            //Console.WriteLine($"Capacity : {list.Capacity} , Count : {list.Count}");

            list.Insert(0,100);
            list.Insert(0, 200);
            list.Insert(0,300);
            //Count = 7 , Capacity = 8
            //foreach (int i in list)
            //    Console.WriteLine($"{i}");
            //Console.WriteLine($"\nCapacity : {list.Capacity} , Count : {list.Count}");
            //list.TrimExcess();
            //Console.WriteLine($"\nCapacity : {list.Capacity} , Count : {list.Count}");

            //******Add

            //*****Trim

            //*****Remove
            ////list.Remove(100);
            ////list.RemoveAt(2);
            ////list.RemoveRange(2,2);
            //Console.WriteLine($"After remove");
            //foreach (int i in list)
            //    Console.WriteLine($"{i}");
            //Console.WriteLine($"\nCapacity : {list.Capacity} , Count : {list.Count}");
            //list.Clear();
            //Console.WriteLine($"\nCapacity : {list.Capacity} , Count : {list.Count}");

            //********Index
            //int firstElement = list[0];
            //Console.WriteLine($"First element : {firstElement}");

            //list[7] = 800;// Indexer can't set , update
            //list[2] = 90000;
            //Console.WriteLine();
            //foreach (int i in list)
            //    Console.WriteLine($"{i}");



            //*********contains
            //bool flag = list.Contains(1000);
            //Console.WriteLine(flag);



            //********Constructors
            //list = new List<int>() {1,2,3,4,5}; //Create array length 0 [array of Type T]
            //list = new List<int>(10);
            //list = new List<int>(new int[] { 1, 2, 3, 4, 5, 6, 7 });//Capacity = 7 , Add elements

            //int[] arr = new int[] {1,2,3,4,5};
            //list = new List<int>(arr);


            //*******Ensure capacity
            //max(2*currentCapacity, ensureCapacityNum)=max(32,35)
            //list.EnsureCapacity(10);
            //Console.WriteLine();
            //Console.WriteLine($"Capacity : {list.Capacity}");
            //list.EnsureCapacity(10);
            //Console.WriteLine($"Capacity : {list.Capacity}");
            //list.EnsureCapacity(35);
            //Console.WriteLine($"Capacity : {list.Capacity}");
            //list.Capacity = 10;
            //list.Count = 20;
            //Console.WriteLine($"{list.Capacity}");

            //******SumList
            int result = SumList(list);
            //list.Add("Mariam"); //Compiler can detect the type safety
            foreach(int i in list)
                Console.WriteLine($"{i}");
            //Console.WriteLine($"Sum of list : {result}");

            #endregion

            //V3
            #region List Methods 
            List<int> numbers = new List<int>();
            ////Array of int length 0
            //Console.WriteLine($"Capacity : {numbers.Capacity} , Count : {numbers.Count}");
            //numbers.Add(1);
            //numbers.Add(2);
            //numbers.Add(3);
            //Console.WriteLine($"Capacity : {numbers.Capacity} , Count : {numbers.Count}");
            ////numbers.AddRange(4,10,20,30);
            //numbers.AddRange(new int[] { 4, 10, 20, 30 });
            //Console.WriteLine($"Capacity : {numbers.Capacity} , Count : {numbers.Count}");
            //1,2,3,4,10,20,30


            //******Add

            //******Add Range

            //*******AsReadOnly
            //To Protect a list from being modified
            //1,2,3,4,10,20,30
            //foreach(int i in numbers)
            //{
            // Console.WriteLine($"{i}");
            //}
            //numbers.AsReadOnly();
            //Console.WriteLine();
            //ReadOnlyCollection<int> readOnlyNumbers = numbers.AsReadOnly();
            //foreach(int i in readOnlyNumbers) 
            //    Console.WriteLine($"{i}");
            ////readOnlyNumbers[0] = 1000;
            ////Console.WriteLine($"First element : {readOnlyNumbers[0]}");
            //numbers[0] = 1000; // Update
            //Console.WriteLine($"\n After change numbers[0] = 1000 ");
            //foreach(int i in readOnlyNumbers)
            //    Console.WriteLine($"{i}");

            //*****BinarySearch
            ////1,2,3,4,10,20,30
            ////int index = numbers.BinarySearch(4);
            ////int index = numbers.BinarySearch(5);// -i-1
            //int index = numbers.BinarySearch(6);// -i-1
            ////index = numbers.BinarySearch(40); //-(Count + 1)
            //index = numbers.BinarySearch(100); //-(Count + 1)
            //Console.WriteLine($"\n BinarySearch result = {index}");


            //*****Clear
            //numbers.Clear(); //Count = 0
            //Console.WriteLine($"Capacity : {numbers.Capacity},  Count : {numbers.Count}"); 


            //*****GetRange 
            //List<int> rangedNumbers = numbers.GetRange(0,4);
            //foreach (int i in rangedNumbers)
            //    Console.WriteLine($"{i}");
            //Console.WriteLine($"Capacity ==> {rangedNumbers.Capacity}");

            //numbers[0] = 1000;
            //Console.WriteLine();
            //foreach (int i in rangedNumbers)
            //    Console.WriteLine($"{i}");

            //******IndexOf , LastIndexOf
            //1,2,3,4,10,20,30
            //int indexOfNum = numbers.IndexOf(10); //Index first appearance of 10
            //int lastIndexOfNum = numbers.LastIndexOf(10);
            //Console.WriteLine($"First index :  {indexOfNum}");
            //Console.WriteLine($"Last index  :   {lastIndexOfNum}");

            //*****Remove , RemoveAt , RemoveRange
            ////numbers.Remove(10);
            ////numbers.RemoveAt(0);
            //numbers.RemoveRange(0,4);
            //foreach (int i in numbers)
            //{
            //    Console.WriteLine($"{i}");
            //}
            //Console.WriteLine($"\n Capacity : {numbers.Capacity} , Count : {numbers.Count}");

            //*****CopyTo
            /*
             * Index : where to start copying from the list
             * array : the destination array
             * arrayIndex : where to start writing inside the destination array
             * count : how many elements to copy
             */
            //int[] arr = new int[15];
            ////numbers.CopyTo(arr);
            ////numbers.CopyTo(arr,3);
            //numbers.CopyTo(2, arr, 3, 4);// 2, 3, 4, 5 ==> Arr starting with 
            //foreach (int i in arr )
            //  Console.WriteLine($"{i}");
            //numbers[0] = 1000;
            //foreach (int i in arr)
            //  Console.WriteLine($"{i}");

            //******Reverse 
            //numbers.Reverse();
            numbers.Reverse(3,3);
            //1,2,3,4,10,20,30
            //0 , 1, 2, 3, 4, 5, 6
            //1, 2, 3 , 20 , 10, 4 , 30
            Console.WriteLine($"After reverse");
            foreach(int i in numbers)
                Console.WriteLine($"{i}");

            //*****Sort 
            //numbers.Sort();
            //Console.WriteLine($"\n After sort");
            //foreach (int i in numbers)
            //    Console.WriteLine($"{i}");

            //*********Slice
            //Console.WriteLine();
            //List<int> result01 = numbers.Slice(0,3);
            //foreach (int i in result01)
            //    Console.WriteLine($"{i}");
            //   Console.WriteLine($"Capacity ==> {result01.Capacity} ");

            //****ToArray 
            //int[] arr = numbers.ToArray();
            //foreach (int i in arr)
            //    Console.WriteLine($"{i}");

            #endregion

            //V4
            #region linkedList
            LinkedList<int> linkedList = new LinkedList<int>();
            //Empty LinkedList 
            //linkedList.Count = 0 , linkedList.First = null , linkedList.Last = null 
            //LinkedList ==> LinkedListNodes ==> value , ref to next , ref to previous
            //***** AddFirst, AddLast
            linkedList.AddFirst(10); //10
            LinkedListNode<int> linkedListNode = new LinkedListNode<int>(20);
            LinkedListNode<int> linkedListNode02 = new LinkedListNode<int>(200);

            linkedList.AddFirst(linkedListNode);
            linkedList.AddLast(100);
            linkedList.AddFirst(linkedListNode02);
            linkedList.AddLast(200);
            //linkedList.AddLast(20);
            //linkedList.AddLast(linkedListNode);
            //LinkedList<int>  linkedList02 = new LinkedList<int>();
            //linkedList02.AddFirst(linkedListNode);
            //20, 10 , 100 , 200 , 20 
            //20,10
            Console.WriteLine($"LinkedList Count = {linkedList.Count}");

            foreach (int i in linkedList)
                Console.WriteLine($"{i}");
               linkedList.Remove(200);
            //linkedList.Remove(linkedListNode);
            //linkedList.RemoveFirst();
            //linkedList.RemoveLast();
                Console.WriteLine();
            foreach (int i in linkedList)
                Console.WriteLine($"{i}");

            Console.WriteLine($"After insert 100000");
            //***** AddAfter , AddBefore
            //linkedList.AddAfter(linkedListNode, 20000);
            LinkedListNode<int> nodeToAdd = new LinkedListNode<int>(100000);
            //linkedList.AddAfter(linkedListNode, new LinkedListNode<int>(100000));
            //linkedList.AddBefore(linkedListNode, 100000);
            //linkedList.AddBefore(linkedListNode, nodeToAdd);

            //foreach (int i in linkedList)
            //    Console.WriteLine($"{i}");


            //****** count , first , last [properties of LinkedList]
            //20 , 10 , 100 , 200
            //Console.WriteLine($"Count of linkedList => {linkedList.Count}");
            //Console.WriteLine($"First node of linkedList ==> {linkedList?.First?.Value}");
            //First 
            //LinkedListNode<int>? firstNode = linkedList.First;
            //LinkedListNode<int>? lastNode = linkedList.Last;


            // **** Value , ValueRef , Next , Previous , List [Properties of LinkedList]
            //Console.WriteLine($"Value of firstNode => {firstNode?.Value}");
            //Console.WriteLine($"Value of lastNode => {lastNode?.Value}");
            //Console.WriteLine($"ValueRef of firstNode => {firstNode?.ValueRef}");
            //Console.WriteLine($"ValueRef of lastNode => {lastNode?.ValueRef}");
            //Console.WriteLine($"Next node of firstNode => {firstNode?.Next?.Value}");
            //LinkedListNode<int>? nextLinkedListNode = firstNode?.Next;
            //Console.WriteLine($"Value of next element of first node = {nextLinkedListNode?.Value}");
            //LinkedListNode<int>? previousNode = lastNode?.Previous;
            //Console.WriteLine($"Value of previous node =  {previousNode?.Value}");
            //LinkedList<int>? linkedList02 = linkedListNode.List; //Return the linked list that the node belong 
            //if (linkedList02 is not null)
            //    foreach (int i in linkedList02)
            //        Console.WriteLine($"{i}");

            #endregion

            //V5
            #region Stack
            //Generic version
            //Stack<int> stack = new Stack<int>(); //arr of t length ==> 0
            //Console.WriteLine($"Capacity : {stack.Capacity} , Count : {stack.Count}");
            //stack.Push(10);
            //Console.WriteLine($"Capacity : {stack.Capacity} , Count : {stack.Count}");//4,1
            //stack.Push(20);
            //stack.Push(30);
            //stack.Push(40);
            //Console.WriteLine($"Capacity : {stack.Capacity} , Count : {stack.Count}");//4,1
            //foreach (int i in stack)
            //{
            //    Console.WriteLine($"{i}");
            //}
            /*
             * 40 ==> Top
             * 30
             * 20
             * 10
             */
            //int topElement =  stack.Peek();//return top element without removing it 
            // int poppedElement =    stack.Pop(); //return top element then removing it 
            //stack.Pop();
            //stack.Pop();
            //stack.Pop();
            //stack.pop();
            //stack.Peek();
            //bool flag = stack.TryPop(out int Result);
            //Console.WriteLine($"Flag ==> {flag}");
            //Console.WriteLine($"Result  ==> {Result}");
            //stack.pop();
            //stack.Clear();
            //while(stack.Count > 0) {
            //    stack.Pop();
            //}

            //Console.WriteLine($"Capacity : {stack.Capacity} , Count : {stack.Count}");
            Console.WriteLine();
            //Console.WriteLine(poppedElement);
            //Console.WriteLine();

            //Console.WriteLine();
            ////Console.WriteLine(topElement);
            //Console.WriteLine();
            //foreach (int i in stack)
            //    Console.WriteLine($"{i}");

            //Non-Generic
            //Stack stack = new Stack();//Create new arr of obj len 0
            //Console.WriteLine($"Count ==> {stack.Count}");
            //stack.Push(10); // Arr of obj len def capacity 10
            //stack.Push("Mariam");
            //stack.Push(true);
            //Console.WriteLine($"Count ==> {stack.Count}");
            //while (stack.Count > 0)
            //{
            //    stack.Pop();
            //}
            //Console.WriteLine($"Count ==> {stack.Count}");
            //stack.Pop();
            //stack.Pop();
            //stack.Pop();
            //stack.Pop();
            //stack.Peek();
            //foreach (int i in stack)
            //   Console.WriteLine($"{i}");

            #endregion

            //V6
            #region Queue
            //Generic version
            //Queue<int> queue = new Queue<int>();
            //Create array of type T[int] length 0
            //Console.WriteLine($"Capacity ==> {queue.Capacity}, Queue ==> {queue.Count}");
            //queue.Enqueue(1);
            //Console.WriteLine($"Capacity ==> {queue.Capacity}, Queue ==> {queue.Count}");
            //queue.Enqueue(2);
            //queue.Enqueue(3);
            //queue.Enqueue(4);
            //1, 2, 3, 4
            //1
            //2
            //3
            //4
            //foreach (int i in queue)
            //    Console.WriteLine($"{i}");
            //int firstElement  = queue.Peek();
            //int firstElement = queue.Dequeue();
            //Console.WriteLine($"\n First element ==> {firstElement}");

            //queue.Dequeue();
            //queue.Dequeue();
            //queue.Dequeue();
            ////queue.Dequeue();
            ////queue.Dequeue();
            //bool peek = queue.TryPeek(out int res);
            //Console.WriteLine($"\npeek ==> {peek}");
            //Console.WriteLine($"\nres ==> {res}");
            //foreach (int i in queue)
            //    Console.WriteLine($"{i}");
            //Console.WriteLine($"\nCapacity ==> {queue.Capacity}, Queue ==> {queue.Count}");



            //foreach (int i in queue)
            //    Console.WriteLine($"{i}");
            //Console.WriteLine($"\nCapacity ==> {queue.Capacity}, Queue ==> {queue.Count}");




            //Non-Generic queue
            //Queue queue = new Queue(10,1.5F); // 150% * 10
            //Console.WriteLine($"Count ==> {queue.Count}");
            //queue.Enqueue("Mariam");
            //queue.Enqueue(1);
            //queue.Enqueue(true);
            //string? name = (string?) queue.Dequeue();
            //queue.Dequeue();
            //queue.Dequeue();
            //queue.Dequeue();



            #endregion
        }
    }
}
