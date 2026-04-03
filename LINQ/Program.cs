using LINQ.Helpers;

namespace LINQ;
internal class Program
{
    static void Main(string[] args)
    {
        // Basic Operations & Aggregations (Q1-Q10)
        // Q1. Find the total value of all products in stock (price × quantity)
       
        var totalStockValue = ListGenerator.ProductList
            .Where(p => p.UnitsInStock > 0)
            .Sum(p => p.UnitPrice * p.UnitsInStock);
        Console.WriteLine($"total value of all products in stock =  {totalStockValue:C}");
        // Q2. Get the first product whose price exceeds the average product price
        // solution 1: using method syntax
        var averagePrice = ListGenerator.ProductList
            .Average(p => p.UnitPrice);
        var firstExpensiveProduct=ListGenerator.ProductList
            .FirstOrDefault(p => p.UnitPrice > averagePrice);
        Console.WriteLine($"first product whose price exceeds the average product price: \n {firstExpensiveProduct}");
        // Q3. Check if there are any employees currently inactive
        var hasInactiveEmployees = ListGenerator.EmployeeList
            .Any(e => !e.IsActive);
        Console.WriteLine($"Are there any employees currently inactive? {hasInactiveEmployees}");
        // Q4. Retrieve the first 5 books ordered alphabetically by title
        var first5Books =ListGenerator.BookList
            .OrderBy(b => b.Title,StringComparer.OrdinalIgnoreCase)
            .Take(5);
        Console.WriteLine("first 5 books ordered alphabetically by title:");
        first5Books.ToList().ForEach(b => Console.WriteLine(b));
        // Q5. Return all unique countries where customers live
        var uniqueCountries=ListGenerator.CustomerList
            .Select(c=>c.Country)
            .Distinct(StringComparer.OrdinalIgnoreCase);
        Console.WriteLine("unique countries where customers live:");
        uniqueCountries.ToList().ForEach(c => Console.WriteLine(c));
        // Q6. Find all employees who have been hired within the last 3 years
        var recentHires=ListGenerator.EmployeeList
            .Where(e => e.HireDate >= DateTime.Now.AddYears(-3));
         Console.WriteLine("employees who have been hired within the last 3 years:");
        recentHires.ToList().ForEach(e => Console.WriteLine(e));
        // Q7. Find all customers who have placed orders worth more than 1000 in total 
        var highValueCustomers=ListGenerator.CustomerList
            .Where(c =>c.Orders!=null && c.Orders.Sum(o => o.Total) > 1000);
         Console.WriteLine("customers who have placed orders worth more than 1000 in total:");
        highValueCustomers.ToList().ForEach(c => Console.WriteLine(c));
        // Q8. Count how many books are out of stock or unavailable
        var outOfStockBooksCount=ListGenerator.BookList
            .Count(b => b.CopiesInStock == 0 || !b.IsAvailable);
         Console.WriteLine($"Number of books that are out of stock or unavailable: {outOfStockBooksCount}");
        // Q9. Calculate the average salary of employees in each department
        var averageSalaryByDepartment=ListGenerator.EmployeeList
            .GroupBy(e => e.Department)
            .Select(g => new { Department = g.Key, AverageSalary = g.Average(e => e.Salary) });
         Console.WriteLine("Average salary of employees in each department:");
        averageSalaryByDepartment.ToList().ForEach(d => Console.WriteLine($"Department: {d.Department}, Average Salary: {d.AverageSalary:C}"));
        // Q10. Find the top 3 most expensive products in each category
        var top3ExpensiveProductsByCategory=ListGenerator.ProductList
            .GroupBy(p => p.Category)
            .Select(g => new { Category = g.Key, TopProducts = g.OrderByDescending(p => p.UnitPrice).Take(3) });
         Console.WriteLine("Top 3 most expensive products in each category:");
        top3ExpensiveProductsByCategory.ToList().ForEach(p => Console.WriteLine($"Category : {p.Category}, {String.Join(",",p.TopProducts )}"));

    }
}
