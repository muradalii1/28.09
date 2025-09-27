//Task1
//Console.WriteLine("cem : ");
//int num = int.Parse(Console.ReadLine()); 


//int sum = 0;
//for (int i = 0; i <= 100; i++)
//    if (i % 2 = 0)
//    {
//        sum += i;
//    }
//    else
//    {
//        sum+=0
//    }
//Console.WriteLine("cut ededlerin cemi:");

//Task3
//using System;

//class Program
//{
//    static void Main(string[] args)
//    {
//        Console.Write("Ədədi daxil edin: ");
//        string eded = Console.ReadLine();

//        Console.WriteLine("Ədədin mərtəbələri:");
//        foreach (char reqem in eded)
//        {
//            Console.WriteLine(reqem);
//        }
//    }
//}

//Task2
//using System;

//class Program
//{
//    static void Main(string[] args)
//    {
//        Console.Write("Ədədi daxil edin: ");
//        int eded = Convert.ToInt32(Console.ReadLine());

//        if (eded < 2)
//        {
//            Console.WriteLine("Bu ədəd nə sadədir, nə də mürəkkəb.");
//            return;
//        }

//        bool sade = true;

//        for (int i = 2; i <= Math.Sqrt(eded); i++)
//        {
//            if (eded % i == 0)
//            {
//                sade = false;
//                break;
//            }
//        }

//        if (sade)
//        {
//            Console.WriteLine("Sadədir");
//        }
//        else
//        {
//            Console.WriteLine("Mürəkkəbdir");
//        }
//    }
//}

//Task4
//using System;

//class Program
//{
//    static void Main(string[] args)
//    {
//        Console.Write("Ədədi daxil edin: ");
//        int eded = Convert.ToInt32(Console.ReadLine());

//        if (eded < 1)
//        {
//            Console.WriteLine("2-nin qüvvəti deyil.");
//            return;
//        }

//        bool quvvetidir = true;

//        while (eded > 1)
//        {
//            if (eded % 2 != 0)
//            {
//                quvvetidir = false;
//                break;
//            }
//            eded /= 2;
//        }

//        if (quvvetidir)
//            Console.WriteLine("2-nin qüvvətidir.");
//        else
//            Console.WriteLine("2-nin qüvvəti deyil.");
//    }
}





