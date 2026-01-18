using System;
using System.Collections;
using System.Collections.Generic;

namespace MyProgram
{
    class NandMArray
    {
        private List<int> arr;
        private HashSet<int> dict;
        public NandMArray(int n, int m)
        {
            this.n = n;
            this.m = m;
            this.arr = new List<int>();
            this.dict = new HashSet<int>();
        }
        public int n
        {
            get; init;
        }
        public int m
        {
            get; set;
        }

        public void pushN(int depth)
        {

            if(depth == 0)
            {
                PrintArr();
                return;
            }
            
            for (int i = 1; i <= this.n; i++)
            {
                if (this.dict.Contains(i) == true)
                    continue;

                arr.Add(i); 
                dict.Add(i);

                pushN(depth - 1);

                arr.RemoveAt(arr.Count - 1);
                dict.Remove(i);
            }
            

        }

        public void PrintArr()
        {
            for(int i=0;i<m;i++)
            {
                Console.Write($"{arr.ElementAt(i)}");
                if (i != n - 1)
                    Console.Write(" ");
            }
            Console.WriteLine();
        }

    }


    class MainApp
    {
        static void Main(string[] args)
        {
            string[] input = Console.ReadLine().Split();
            NandMArray array = new NandMArray(Int32.Parse(input[0]),Int32.Parse(input[1]));

            array.pushN(array.m); //?
        }
    }
}