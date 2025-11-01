

//Assi (1)

//int[] arry = new int[5];

//for ( int i = 0; i < 5; i++) 
//{
//    Console.WriteLine($"enter the number{i + 1}");
//  int input = Convert.ToInt32(Console.ReadLine());
//    arry[i] = input;
//}

//int max = 0;
//for ( int i = 0; i < 5; i++) 
//{
//    if (max < arry[i]) 
//    {
//    max = arry[i];
//    }
//}
//Console.WriteLine($"the max number is ; {max}" );


//Assi(2)

//int[] arry = new int[5];

//for (int i = 0; i < arry.Length ; i++)
//{
//    Console.Write($"enter the number");
//    arry[i] =int.Parse(Console.ReadLine());

//}
//for (int i = arry.Length-1;  i>= 0; i--) 
//{
//    Console.Write(arry[i] +  " ");
//}

//Assi(3)
Dictionary<char, string> dic = new Dictionary<char, string>();

dic.Add('s', "string tast");
foreach (var item in dic) 
{
    Console.WriteLine(item.Key + " " + item.Value);
}