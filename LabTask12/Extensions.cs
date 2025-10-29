using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace LabTask12;
//{;'
//    internal static class Extensions
//    {
//        public static string CapitalizeFirstLetter(this string name)
//        {
//            if (string.IsNullOrEmpty(name)) return name;
//            return char.ToUpper(name[0]) + name.Substring(1);
//        }
//    }
//}

//internal static class Extension
//{
//    public static int Square(this int number)
//    {
//        if (number == 0) return number ;
//        return number * number ;

//    }
//}


//internal static class Extension
//{
//    public static int AverageValue(this int number)
//    {
//        if(number  == 0) return number ;
//        return number  / 2;
//    }
//}

//internal static class Extension
//{
//    public static int WordCount(this string word)
//    {
//        return word.Trim().Split(" ", StringSplitOptions.RemoveEmptyEntries).Length;
//    }
//}

internal static  class Extension
{
    public static void ShowInfo(this Book book)
    {
        Console.WriteLine(book.Name +" "+book.Author);
    }
}