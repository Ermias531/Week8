using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Week8_GreedyAlgos
{
    internal class Program
    {
        static void Main(string[] args)
        {

            //Excersice 1 \\

            int A = 1;
            int B = 5;
            int C = 10;
            int D = 25;
            int E = 50;
            int sum = 0;

            int[] Exercises = new int[] {1, 5, 10, 25, 50};

            List<int> testToTake = new List<int>();

            MinExercises(12, Exercises);

            int Sum() // returns the Sum of the Excercice array to be used later. not being used for the code 
            {
                for (int i = 0; i < Exercises.Length; i++)
                {
                    sum += Exercises[i];
                }

                return sum;
            }

            void MinExercises(int n, int[] arrayex){

                while (testToTake.Sum() < n)
                {
                    int currentTest = 0;

                    for (int i = 0; i < arrayex.Length; i++)
                    {
                        if (arrayex[i] > currentTest && arrayex[i] <= n- testToTake.Sum())
                        {
                            currentTest = arrayex[i];
                        }
                    }

                    testToTake.Add(currentTest);
                }
                    
       

            }

            Console.WriteLine(string.Join(", ", testToTake));







        }
    }
}
