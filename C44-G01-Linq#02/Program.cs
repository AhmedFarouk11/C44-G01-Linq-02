using System.Runtime.Intrinsics.X86;
using System.Text.RegularExpressions;

namespace C44_G01_Linq_02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //========================Element Operators========================
            #region Q1
            //var FirstProduct = (from p in 
            //                       ListGenerators.ProductList.Where(p => p.UnitsInStock == 0)
            //                    select p).FirstOrDefault();
            //if (FirstProduct != null)
            //    Console.WriteLine($"First out-of-stock product: {FirstProduct.ProductName}");
            //else
            //    Console.WriteLine("No out-of-stock product found.");
            #endregion
            #region Q2
            //var firstProduct = (from p in ListGenerators.ProductList.Where(p => p.UnitPrice > 1000)
            //                    select p).FirstOrDefault();

            //if (firstProduct != null)
            //    Console.WriteLine($"{firstProduct.ProductName} - {firstProduct.UnitPrice}");
            //else
            //    Console.WriteLine("No product found more than 1000.");

            #endregion
            #region Q3
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var Getsecound = Arr.Where(n => n > 5).Skip(1).FirstOrDefault();
            //Console.WriteLine($"Second number greater than 5 = {Getsecound}");

            #endregion
            //========================Aggregator Operators========================
            #region Q1
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //int oddCount = Arr.Count(n => n % 2 != 0);
            //Console.WriteLine($"Number of odd numbers = {oddCount}");
            #endregion
            #region Q2
            //var custList =  ListGenerators.CustomerList
            //               .Select(c =>new
            //               {
            //                   CustomerName = c.CustomerName,
            //                   OrderCount = c.Orders.Length,
            //               });

            //foreach (var c in custList)
            //{
            //    Console.WriteLine($"Customer: {c.CustomerName} , Orders Count = {c.OrderCount}");
            //}
            #endregion
            #region Q3
            //var cat = ListGenerators.ProductList.GroupBy(p=>p.Category)
            //          .Select(s => new
            //          {
            //              Categoryname = s.Key,
            //              productcount = s.Count()
            //          });

            //foreach (var c in cat)
            //{
            //    Console.WriteLine($"Category: {c.Categoryname}, Products: {c.productcount}");
            //}
            #endregion
            #region Q4
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //var totalnum = Arr.Sum();
            //Console.WriteLine($"Total = {totalnum}");
            #endregion
            #region Q5
            //string[] words = File.ReadAllLines("dictionary_english.txt");
            //var totalchars = words.Sum(w=>w.Length);
            //Console.WriteLine($"Total characters in the file = {totalchars}");
            #endregion
            #region Q6
            //string[] words = File.ReadAllLines("dictionary_english.txt");
            //var shortestword = words.Min(w => w.Length);
            //Console.WriteLine($"The length of the shortest word is: {shortestword}");

            #endregion
            #region Q7
            //string[]  words = File.ReadAllLines("dictionary_english.txt");
            //var Longestword = words.Max(w => w.Length);
            //Console.WriteLine($"The length of the Longest word is: {Longestword}");

            #endregion
            #region Q8
            //string[] words = File.ReadAllLines("dictionary_english.txt");
            //var averageLength = words.Average(w => w.Length);
            //Console.WriteLine($"The average of the Length of the word is :{averageLength} ");
            #endregion
            #region Q9
            //var Totalunits =from c in ListGenerators.ProductList
            //                 group c by c.Category into g
            //                 select new
            //                 {
            //                     CategoryName = g.Key,
            //                     TotalUnitsInStock = g.Sum(p => p.UnitsInStock)
            //                 };

            //foreach (var u in Totalunits)
            //{
            //    Console.WriteLine($"Category Name - {u.CategoryName},Total Unit in stock: {u.TotalUnitsInStock}");
            //}

            #endregion
            #region Q10
            //var cheapestprice = from c in ListGenerators.ProductList
            //                    group c by c.Category into g
            //                    select new 
            //                    {
            //                        category = g.Key,
            //                        CheapestPrice = g.Min(p => p.UnitPrice)
            //                    };
            //foreach (var item in cheapestprice) 
            //{
            //    Console.WriteLine($"Category: {item.category}, Cheapest Price: {item.CheapestPrice}");
            //}
            #endregion
            #region Q11
            // var cheapestProductsByCategory =
            //from p in ListGenerators.ProductList
            //group p by p.Category into g
            //let minPrice = g.Min(p => p.UnitPrice)   
            //from prod in g
            //where prod.UnitPrice == minPrice         
            //select new
            //{
            //    Category = g.Key,
            //    ProductName = prod.ProductName,
            //    Price = prod.UnitPrice
            //};

            // foreach (var item in cheapestProductsByCategory)
            // {
            //     Console.WriteLine($"Category: {item.Category}, Product: {item.ProductName}, Price: {item.Price}");
            // }
            #endregion
            #region Q12
            //var mostexpensive = from p in ListGenerators.ProductList
            //                    group p by p.Category into g
            //                    select new
            //                    {
            //                        category = g.Key,
            //                        MostExpensivePrice = g.Max(p => p.UnitPrice)
            //                    };
            //foreach (var item in mostexpensive)
            //{
            //                   Console.WriteLine($"Category: {item.category}, Most Expensive Price: {item.MostExpensivePrice}");
            //}

            #endregion
            #region Q13
            //var mostExpensiveProductsByCategory = from p in ListGenerators.ProductList
            //                                      group p by p.Category into g
            //                                      let maxPrice = g.Max(p => p.UnitPrice)
            //                                        from prod in g
            //                                        where prod.UnitPrice == maxPrice
            //                                        select new
            //                                        {
            //                                            Category = g.Key,
            //                                            ProductName = prod.ProductName,
            //                                            Price = prod.UnitPrice
            //                                        };
            //foreach (var item in mostExpensiveProductsByCategory)
            //{                 Console.WriteLine($"Category: {item.Category}, Product: {item.ProductName}, Price: {item.Price}");
            //}
            #endregion
            #region Q14
            //var averagepriceofeachgategory = from p in ListGenerators.ProductList
            //                                group p by p.Category into g
            //                                select new
            //                                {
            //                                    category = g.Key,
            //                                    AveragePrice = g.Average(p => p.UnitPrice)
            //                                };
            //foreach (var item in averagepriceofeachgategory)
            //{
            //    Console.WriteLine($"Category: {item.category}, Average Price: {item.AveragePrice}");
            //}
            #endregion
            //========================Set Operators========================
            #region Q1
            //var uniquenames = (from p in ListGenerators.ProductList
            //                  select p.Category).Distinct();
            //foreach (var name in uniquenames)
            //{
            //    Console.WriteLine(name);
            //}
            #endregion
            #region Q2
            //var uniqueFirstLetters =
            //  (from p in ListGenerators.ProductList
            //   select p.ProductName.Substring(0, 1).ToUpper())
            //  .Union(
            //  from c in ListGenerators.CustomerList
            //  select c.CustomerName.Substring(0, 1).ToUpper());

            //Console.WriteLine("Unique first letters from Product and Customer names:");
            //foreach (var letter in uniqueFirstLetters)
            //{
            //    Console.WriteLine(letter);
            //}
            #endregion
            #region Q3
            // var commonFirstLetters =
            //(from p in ListGenerators.ProductList
            // select p.ProductName.Substring(0, 1).ToUpper())
            //.Intersect(
            //from c in ListGenerators.CustomerList
            //select c.CustomerName.Substring(0, 1).ToUpper());

            // Console.WriteLine("Common first letters between Product names and Customer names:");
            // foreach (var letter in commonFirstLetters)
            // {
            //     Console.WriteLine(letter);
            // }
            #endregion
            #region Q4
            // var productFirstLetters =
            //from p in ListGenerators.ProductList
            //select p.ProductName.Substring(0, 1).ToUpper();

            // var customerFirstLetters =
            //     from c in ListGenerators.CustomerList
            //     select c.CustomerName.Substring(0, 1).ToUpper();

            // var result = productFirstLetters.Except(customerFirstLetters);

            // Console.WriteLine("First letters of products not found in customers:");
            // foreach (var letter in result)
            // {
            //     Console.WriteLine(letter);
            // }
            #endregion
            #region Q5
            // var productLast3 =
            //from p in ListGenerators.ProductList
            //select p.ProductName.Length >= 3
            //    ? p.ProductName.Substring(p.ProductName.Length - 3)
            //    : p.ProductName; 

            // var customerLast3 =
            //     from c in ListGenerators.CustomerList
            //     select c.CustomerName.Length >= 3
            //         ? c.CustomerName.Substring(c.CustomerName.Length - 3)
            //         : c.CustomerName;

            // var result = productLast3.Concat(customerLast3);

            // Console.WriteLine("Last 3 characters of each Product and Customer name (with duplicates):");
            // foreach (var str in result)
            // {
            //     Console.WriteLine(str);
            // }
            #endregion
            //========================Partitioning Operators========================
            #region Q1
            //var first3orders = (from c in ListGenerators.CustomerList
            //                   where c.City == "Washington"
            //                   from o in c.Orders
            //                   select o).Take(3);

            //Console.WriteLine("First 3 orders from customers in Washington:");
            //foreach (var order in first3orders)
            //{
            //    Console.WriteLine($"OrderID: {order.OrderID}, Date: {order.OrderDate.ToShortDateString()}, Total: {order.Total}");
            //}
            #endregion
            #region Q2
            //  var result =
            //(from c in ListGenerators.CustomerList
            // where c.City == "Washington"
            // from o in c.Orders
            // select o)
            //.Skip(2);   

            //  Console.WriteLine("All but the first 2 orders from customers in Washington:");
            //  foreach (var order in result)
            //  {
            //      Console.WriteLine($"OrderID: {order.OrderID}, Date: {order.OrderDate.ToShortDateString()}, Total: {order.Total}");
            //  }
            #endregion
            #region Q3
            //int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var result = numbers.TakeWhile((num, index) => num >= index);

            //Console.WriteLine("Result:");
            //foreach (var n in result)
            //{
            //    Console.WriteLine(n);
            //}
            #endregion
            #region Q4
            //int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var res = numbers.Where(n => n % 3 == 0);
            //Console.WriteLine("Result:");
            //foreach (var n in res)
            //{
            //    Console.WriteLine(n);
            //}
            #endregion
            #region Q5
            //int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //var result = numbers.SkipWhile((num, index) => num >= index);

            //Console.WriteLine("Result:");
            //foreach (var n in result)
            //{
            //    Console.WriteLine(n);
            //}
            #endregion
            //========================Quantifiers================================
            #region Q1
            //string[] words = File.ReadAllLines("dictionary_english.txt");
            //var contaionsei = words.Any(w => w.Contains("ei"));
            //Console.WriteLine($"Any word contains 'ei': {contaionsei}");
            #endregion
            #region Q2
            //var prodoutofstock = from p in ListGenerators.ProductList
            //                     group p by p.Category into g
            //                     where g.Any(p => p.UnitsInStock == 0)
            //                     select new
            //                     {
            //                         category = g.Key,
            //                         products = g.ToList()
            //                     };
            //foreach (var group in prodoutofstock)
            //{
            //    Console.WriteLine($"Category: {group.category}");
            //    foreach (var product in group.products)
            //    {
            //        Console.WriteLine($"   {product.ProductName} (Stock={product.UnitsInStock})");
            //    }
            //}
            #endregion
            #region Q3
            //var prodinstock = from p in ListGenerators.ProductList
            //                  group p by p.Category into g
            //                  where g.Any(prod => prod.UnitsInStock > 0)
            //                  select new
            //                  {
            //                      category = g.Key,
            //                      products = g.ToList()
            //                  };
            //foreach (var group in prodinstock)
            //{
            //    Console.WriteLine($"Category: {group.category}");
            //    foreach (var product in group.products)
            //    {
            //        Console.WriteLine($"   {product.ProductName} (Stock={product.UnitsInStock})");
            //    }
            //}
            #endregion
            //========================Grouping Operators================================
            #region Q1
            //List<int> numbers = new List<int> { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15 };

            //var result =
            //    from n in numbers
            //    group n by n % 5 into g
            //    select new
            //    {
            //        Remainder = g.Key,
            //        Numbers = g.ToList()
            //    };


            //foreach (var group in result)
            //{
            //    Console.WriteLine($"Numbers with a reminder of {group.Remainder} when divided by 5 :");
            //    Console.WriteLine(string.Join(", \n", group.Numbers));
            //}
            #endregion
            #region Q2
            //string[] words = File.ReadAllLines(@"dictionary_english.txt");


            //var groupedWords =
            //    from word in words
            //    group word by word[0] into g
            //    orderby g.Key
            //    select new
            //    {
            //        FirstLetter = g.Key,
            //        Words = g.ToList()
            //    };


            //foreach (var group in groupedWords)
            //{
            //    Console.WriteLine($"First Letter '{group.FirstLetter}' → {group.Words.Count} words");
            //    Console.WriteLine(string.Join(", ", group.Words.Take(10)) + " ..."); 
            //    Console.WriteLine();
            //}
            #endregion
            #region Q3
            //String[] Arr = { "from", "salt", "earn", " last", "near", "form" };
            //var grouped = Arr.GroupBy(
            //         word => new string(word.Trim().OrderBy(c => c).ToArray()),
            //         StringComparer.OrdinalIgnoreCase 
            //     );

        
            //foreach (var group in grouped)
            //{
            //    Console.WriteLine($"Group Key = {group.Key}");
            //    Console.WriteLine(string.Join(", ", group));
            //    Console.WriteLine();
            //}

            #endregion
        }
    }
}
