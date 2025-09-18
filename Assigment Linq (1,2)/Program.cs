using Assigment_Linq__1_2_.File;
using Assigment_Linq__1_2_.File.Demo.Data;
using Demo.Data;

namespace Assigment_Linq__1_2_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Restriction Operators
            #region Example01
            //1
            //var OutOfStockProducts = from p in ListGenerator.ProductList
            //                         where p.UnitsInStock == 0
            //                         select p;

            //foreach (var p in OutOfStockProducts)
            //{
            //    Console.WriteLine($"{p.ProductName} - {p.UnitPrice}");
            //}
            #endregion

            #region Example02
            //var stockinCost = from p in ListGenerator.ProductList
            //                  where p.UnitsInStock > 0 && p.UnitPrice > 3.00m
            //                  select p;

            //foreach (var p in stockinCost)
            //{
            //    Console.WriteLine($"{p.ProductName} - {p.UnitPrice}");
            //}
            #endregion

            #region Example03
            //string[] Arr = { "zero", "one", "two", "three", "four",
            //     "five", "six", "seven", "eight", "nine" };

            //var digits =
            //    from digit in Arr.Select((name, index) => new { Name = name, Value = index })
            //    where digit.Name.Length < digit.Value
            //    select digit.Name;

            //foreach (var p in digits)
            //{
            //    Console.WriteLine($"{digits}");
            //}

            #endregion
            #endregion

            #region Ordering Operators
            #region Example01
            //var productsByName =
            //from p in ListGenerator.ProductList
            //orderby p.ProductName
            //select p;

            //foreach (var p in productsByName)
            //{
            //    Console.WriteLine($"{p.ProductName} - {p.UnitPrice}");
            //}

            #endregion

            #region Example02
            //string[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };

            //var caseInsensitiveSort = Arr
            //    .OrderBy(w => w, StringComparer.OrdinalIgnoreCase);


            //foreach (var w in caseInsensitiveSort)
            //{
            //    Console.WriteLine($"{caseInsensitiveSort}");
            //}


            #endregion

            #region Example03
            //var productsByStock =
            //from p in ListGenerator.ProductList
            //orderby p.UnitsInStock descending
            //select p;

            //foreach (var p in productsByStock)
            //{
            //    Console.WriteLine($"{p.ProductName} - {p.UnitPrice}");
            //}
            #endregion

            #region Example04
            //string[] Arr = {"zero", "one", "two", "three", "four",
            //    "five", "six", "seven", "eight", "nine"};

            //var digitsSorted =
            //    Arr.OrderBy(d => d.Length).ThenBy(d => d);

            //foreach (var d in digitsSorted)
            //{
            //    Console.WriteLine($"{d}");
            //}


            #endregion

            #region Example05
            //        string[] Arr = {"zero", "one", "two", "three", "four",
            //                    "five", "six", "seven", "eight", "nine"};

            //        var wordsSorted =
            //Arr.OrderBy(w => w.Length)
            //   .ThenBy(w => w, StringComparer.OrdinalIgnoreCase);

            //        foreach (var w in wordsSorted)
            //        {
            //            Console.WriteLine($"{w}");
            //        }
            #endregion

            #region Example06
            //var productsByCategoryAndPrice =
            //from p in ListGenerator.ProductList
            //orderby p.Category, p.UnitPrice descending
            //select p;

            //foreach (var p in productsByCategoryAndPrice)
            //{
            //    Console.WriteLine($"{p.ProductName} - {p.UnitPrice}");
            //}
            #endregion

            #region Example07
            //string[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            //var wordsDescSorted =
            //Arr.OrderBy(w => w.Length)
            //.ThenByDescending(w => w, StringComparer.OrdinalIgnoreCase);

            //foreach (var w in wordsDescSorted)
            //{
            //    Console.WriteLine($"{w}");
            //}
            #endregion

            #region Example08
            //string[] Arr = {"zero", "one", "two", "three", "four",
            //    "five", "six", "seven", "eight", "nine"};

            //var digitsSecondI =
            //    Arr.Where(d => d.Length > 1 && d[1] == 'i')
            //       .Reverse();

            //foreach (var d in digitsSecondI)
            //    {
            //    Console.WriteLine($"{d}");
            //}
            #endregion
            #endregion

            #region Transformation Operators
            #region Example01
            //var productNames =
            //from p in ListGenerator.ProductList
            // select p.ProductName;

            //foreach (var n in productNames)
            //    {
            //    Console.WriteLine($"{n}");
            //}
            #endregion

            #region Example02
            //string[] words = { "aPPLE", "BlUeBeRrY", "cHeRry" };

            //var upperLower =
            //    from w in words
            //    select new { Upper = w.ToUpper(), Lower = w.ToLower() };

            //foreach (var ul in upperLower)
            //    Console.WriteLine(ul);
            #endregion

            #region Example03
            //var productInfo =
            //from p in ListGenerator.ProductList
            //select new { p.ProductName, Price = p.UnitPrice, p.Category };

            //foreach (var p in productInfo)
            //    Console.WriteLine(p);
            #endregion

            #region Example04
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //var matches =
            //    Arr.Select((num, index) => new { Number = num, Index = (num == index) });

            //foreach (var m in matches)
            //    Console.WriteLine(m);
            #endregion

            #region Example05
            //int[] numbersA = { 0, 2, 4, 5, 6, 8, 9 };
            //int[] numbersB = { 1, 3, 5, 7, 8 };

            //var Numbers =
            //    from a in numbersA
            //    from b in numbersB
            //    where a < b
            //    select new { A = a, B = b };



            //foreach (var n in Numbers)
            //    Console.WriteLine(n);
            #endregion

            #region Example06
            //var smallOrders =
            //from c in ListGenerator.CustomerList
            //from o in c.Orders
            //where o.Total < 500.00M
            //select o;

            //foreach (var o in smallOrders)
            //    Console.WriteLine(o);
            #endregion

            #region Example07
            // var recentOrders =
            //from c in ListGenerator.CustomerList
            //from o in c.Orders
            //where o.OrderDate.Year >= 1998
            //select o;

            // foreach (var o in recentOrders)
            //     Console.WriteLine(o);
            #endregion
            #endregion

            #region Element Operators

            #region Example01
            //var firstOutOfStock =
            //ListGenerator.ProductList.First(p => p.UnitsInStock == 0);

            //Console.WriteLine(firstOutOfStock); 
            #endregion

            #region Example02
            //var firstExpensive =
            //ListGenerator.ProductList.FirstOrDefault(p => p.UnitPrice > 1000);

            //Console.WriteLine(firstExpensive);
            #endregion

            #region Example03
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //var secondGreaterThan5 =
            //    Arr.Where(n => n > 5).ElementAt(1);

            //foreach (var n in Arr)
            //{
            //    Console.WriteLine(n);
            //}
            #endregion

            #endregion

            #region Aggregate Operators

            #region Example01
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //var oddCount = Arr.Count(n => n % 2 != 0);

            //foreach (int n in Arr) 
            //    Console.WriteLine(n);

            #endregion

            #region Example02
            //var customerOrdersCount =
            // from c in ListGenerator.CustomerList
            //select new { c.CustomerID, OrdersCount = c.Orders.Count() };


            //foreach (var c in customerOrdersCount)
            //    Console.WriteLine(c);
            #endregion

            #region Example03
            //var categoryCounts =
            //   from p in ListGenerator.ProductList
            //group p by p.Category into g
            // select new { Category = g.Key, Count = g.Count() };

            //foreach (var c in categoryCounts)
            //    Console.WriteLine(c);

            #endregion

            #region Example04
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var total = Arr.Sum();

            //Console.WriteLine(total);
            #endregion

            #region Example05
            //string[] Nmae = { "zero", "one", "two", "three", "four",
            //    "five", "six", "seven", "eight", "nine" };

            // var totalChars = Nmae.Sum(n => n.Length);

            // Console.WriteLine(totalChars);
            #endregion

            #region Example06
            //var shortestWord = Nmae.Min(w => w.Length);

            //Console.WriteLine(shortestWord);

            #endregion

            #region Example07
            //var total = Nmae.Max(w => w.Length);
            //Console.WriteLine(total);
            #endregion

            #region Example08
            //var averageChars = Nmae.Average(w => w.Length);
            //Console.WriteLine(averageChars);
            #endregion

            #region Example09
            //var totalUnitsByCategory =
            //from p in ListGenerator.ProductList
            //group p by p.Category into g
            // select new { Category = g.Key, TotalUnits = g.Sum(p => p.UnitsInStock) };

            //foreach (var c in totalUnitsByCategory)
            //    Console.WriteLine(c);
            #endregion

            #region Example10
            //var minPriceByCategory =
            //from p in ListGenerator.ProductList
            //group p by p.Category into g
            //select new { Category = g.Key, MinPrice = g.Min(p => p.UnitPrice) };

            //foreach (var c in minPriceByCategory)
            //    Console.WriteLine(c);
            #endregion

            #region Example11
            //var cheapestProducts =
            //from p in ListGenerator.ProductList
            //group p by p.Category into g
            //let minPrice = g.Min(p => p.UnitPrice)
            // from p02 in g
            //where p02.UnitPrice == minPrice
            // select new { p02.Category, p02.ProductName, p02.UnitPrice };

            //foreach (var c in cheapestProducts)
            //    Console.WriteLine(c);
            #endregion

            #region Example12
            //var maxPriceByCategory =
            //from p in ListGenerator.ProductList
            //  group p by p.Category into g
            // select new { Category = g.Key, MaxPrice = g.Max(p => p.UnitPrice) };

            //foreach (var item in maxPriceByCategory)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region Example13
            //var maxPriceByCategory =
            //from p in ListGenerator.ProductList
            //  group p by p.Category into g
            // select new { Category = g.Key, MaxPrice = g.Max(p => p.UnitPrice) };

            //foreach (var item in maxPriceByCategory)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region Example14
            //        var avgPriceByCategory =
            //from p in ListGenerator.ProductList
            //group p by p.Category into g
            //select new { Category = g.Key, AvgPrice = g.Average(p => p.UnitPrice) };

            //        foreach (var item in avgPriceByCategory)
            //        {
            //            Console.WriteLine(item);
            //        }
            #endregion



            #endregion

            #region Set Operators

            #region Example01
            //var uniqueCategories =
            //(from p in ListGenerator.ProductList
            //select p.Category).Distinct();

            //foreach (var c in uniqueCategories)
            //{
            //    Console.WriteLine(c);
            //}
            #endregion

            #region Example02
            //        var uniqueFirstLetters =
            //(from p in ListGenerator.ProductList
            // select p.ProductName[0])
            //.Union(from c in ListGenerator.CustomerList
            //       select c.CustomerName[0]);

            //        foreach (var c in uniqueFirstLetters)
            //        {
            //            Console.WriteLine(c);
            //        }
            #endregion

            #region Example03
            //        var commonFirstLetters =
            //(from p in ListGenerator.ProductList
            // select p.ProductName[0])
            //.Intersect(from c in ListGenerator.CustomerList
            //           select c.CustomerName[0]);

            //        foreach (var c in commonFirstLetters)
            //        {
            //            Console.WriteLine(c);
            //        }

            #endregion

            #region Example04
            //        var productOnlyFirstLetters =
            //(from p in ListGenerator.ProductList
            // select p.ProductName[0])
            //.Except(from c in ListGenerator.CustomerList
            //        select c.CustomerName[0]);

            //        foreach (var c in productOnlyFirstLetters)
            //        {
            //            Console.WriteLine(c);
            //        }
            #endregion

            #region Example05
            //        var lastThreeChars =
            //(from p in ListGenerator.ProductList
            // select p.ProductName.Substring(p.ProductName.Length - 3))
            //.Concat(from c in ListGenerator.CustomerList
            //        select c.CustomerName.Substring(c.CustomerName.Length - 3));

            //        foreach (var c in lastThreeChars ) {
            //            Console.WriteLine(c);
            //        }
            #endregion
            #endregion

            #region Quantifiers

            #region Example01

            //    string[] words = { "Yehia", "His", "Mayis", "Myis" };
            //    var hasEi = words.Any(w => w.Contains("ei"));

            //foreach (var w in words)
            //    {
            //        Console.WriteLine(w);
            //    }
            #endregion

            #region Example02
            //var categoriesWithOutOfStock =
            //from p in ListGenerator.ProductList
            // group p by p.Category into g
            // where g.Any(prod => prod.UnitsInStock == 0)
            // select g;

            //foreach (var cat in categoriesWithOutOfStock)
            //    Console.WriteLine(cat);
            #endregion

            #region Example03
            //        var categoriesAllInStock =
            //from p in ListGenerator.ProductList
            //group p by p.Category into g
            //where g.All(pro => pro.UnitsInStock > 0)
            //select g;

            //        foreach (var cat in categoriesAllInStock)
            //            Console.WriteLine(cat);
            #endregion



            #endregion

            #region Grouping Operators

            #region Example01
            //List<int> numbers = new List<int> { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15 };

            //var query =
            //    from n in numbers
            //    group n by n % 5 into g
            //    select new { Remainder = g.Key, Numbers = g };

            //foreach (var grp in query)
            //{
            //    Console.WriteLine($"Remainder: {grp.Remainder}");
            //    foreach (var n in grp.Numbers)
            //        Console.WriteLine($"  {n}");
            //}
            #endregion

            #region Example02
            //string[] words = {"Hello" , "HIIII" , "Haaay" , "Yehia" , "Yasmeen" , "Ameer" , "Ahmed" , "Ali" , "Sayed" , "Saeed" };

            //var query =
            //    from w in words
            //    group w by w[0] into g
            //    orderby g.Key
            //    select g;

            //foreach (var grp in query)
            //{
            //    Console.WriteLine($"Words starting with '{grp.Key}':");
            //    foreach (var w in grp)
            //        Console.WriteLine($"  {w}");
            //}
            #endregion

            #region Example03



            #endregion
            #endregion



        }
    }
}
