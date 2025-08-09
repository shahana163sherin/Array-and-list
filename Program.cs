namespace ConsoleApp4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Arrays and lists");
            int[] arr = new int[5];
            arr[0] = 1;
            arr[1] = 2;
            arr[2] = 3;
            arr[3] = 4;
            arr[4] = 5;
            Console.WriteLine(arr[0]);
            for (int i = 0; i < arr.Length; i++)
            {
                Console.WriteLine(arr[i]);
            }
            Console.WriteLine("-----------------------------------------");
            Console.WriteLine();

            int[] num = { 1, 5, 3, 7, 7 };
            Console.WriteLine(num[3]);
            foreach (int i in num)
            {
                Console.WriteLine(i);
            }
            Console.WriteLine("-----------------------------------------");
            Console.WriteLine("2d array");
            Console.WriteLine();
            int[,] exm = new int[3, 3];
            exm[0, 0] = 6;
            exm[0, 1] = 7;
            exm[0, 2] = 3;
            exm[1, 0] = 1;
            exm[1, 1] = 3;
            exm[1, 2] = 7;
            exm[2, 0] = 5;
            exm[2, 1] = 4;
            exm[2, 2] = 3;
            for (int i = 0; i < exm.GetLength(0); i++)
            {
                for (int j = 0; j < exm.GetLength(1); j++)
                {
                    Console.WriteLine(exm[i, j]);
                }
            }
            foreach (int i in exm)
            {
                Console.WriteLine(i);
                Console.WriteLine("");
            }




            Console.WriteLine("-----------------------------------------");
            List<int> list = new List<int>() { 2, 4, 6, 7, 5, 4 };
            list.Add(10);
            list.Insert(3, 8);
            list.Remove(4);
            for (int l = 0; l < list.Count; l++)
            {
                Console.WriteLine(list[l]);

            }

            foreach (int i in list)
            {
                Console.WriteLine(i);

            }
            Console.ReadKey();

            Console.WriteLine("-----------------------------------------");
            Console.WriteLine("Sum of 2D Array");



            Console.WriteLine("Enter Number of Rows");
            int row = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter number of columns");
            int col = Convert.ToInt32(Console.ReadLine());
            int[,] matrix = new int[row, col];
            Console.WriteLine("");
             for (int i=0; i < matrix.GetLength(0); i++)
            {
                for(int j = 0;j< matrix.GetLength(1); j++)
                {
                    Console.WriteLine($"Element at position {i + 1} and {j + 1} are : ");
                    matrix[i, j] = Convert.ToInt32(Console.ReadLine());
                   
                }
            }
            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    Console.WriteLine(matrix[i,j]);
                    

                }
            }
            int sum = 0;
            if(row == col) {
                for (int i = 0; i < matrix.GetLength(0); i++)
                {
                    for (int j = 0; j < matrix.GetLength(1); j++)
                    {
                        sum += matrix[i, j];

                    }
                }

                Console.WriteLine(sum);
            }
            else
            {
                Console.WriteLine("Matrix is not square, cannot calculate sum of diagonal elements.");
            }
            


        }
    }
}
