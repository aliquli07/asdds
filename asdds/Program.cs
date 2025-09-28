using System;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using Z.Dapper.Plus;
using Dapper;
using Microsoft.Data.SqlClient;
class Program
{
    static async Task Main()
    {
        Console.WriteLine("1.-------------");
        int n = 7;
        bool cutdurmu = await CutOrNot(n);
        Console.WriteLine(cutdurmu);

        Console.WriteLine("2.-------------");

        n = 12321;

        bool Polindrome = await IsPalindrome(n);

        Console.WriteLine(Polindrome);

        Console.WriteLine("3.-------------");


        //Bunlardi Funksiyalar ____

        //await AuthorsBring();

        //await AuthorsAndCategoryBring();

        //await BooksAndCategoryBring();

    }
    static Task<bool> CutOrNot(int n)
    {
        return Task.Run(() => (n % 2) != 0);
    }

    static Task<bool> IsPalindrome(int n)
    {
        return Task.Run(() =>
        {

            if (n < 0)
            {
                return false;
            }

            string str = n.ToString();
            int i = 0, j = str.Length - 1;
            while (i < j)
            {
                if (str[i] != str[j]) { return false; }
                i++;
                j--;
            }
            return true;
        });
    }

    static Task AuthorsBring()
    {
        return Task.Run(async () =>
        {
            var cs = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=Library;Integrated Security=True;";

            using var con = new System.Data.SqlClient.SqlConnection(cs);

            var authors = await con.QueryAsync<string>("SELECT FirstName FROM Authors");

            foreach (var author in authors)
            {
                Console.WriteLine(author);
            }

        });
    }

    static async Task AuthorsAndCategoryBring()
    {
        var cs = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=Library;Integrated Security=True;";

        using var con1 = new System.Data.SqlClient.SqlConnection(cs);
        using var con2 = new System.Data.SqlClient.SqlConnection(cs);

        await Task.WhenAll(
            Task.Run(async () =>
            {
                await con1.OpenAsync();
                var authors = await con1.QueryAsync<string>("SELECT FirstName FROM Authors");
                Console.WriteLine("Authors:");
                foreach (var a in authors) Console.WriteLine(a);
            }),
            Task.Run(async () =>
            {
                await con2.OpenAsync();
                var categories = await con2.QueryAsync<string>("SELECT Name FROM Categories");
                Console.WriteLine("\nCategories:");
                foreach (var c in categories) Console.WriteLine(c);
            })
        );
    }

    static async Task BooksAndCategoryBring()
    {
        var cs = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=Library;Integrated Security=True;";

        using var con = new System.Data.SqlClient.SqlConnection(cs);
        await con.OpenAsync();


        var authors = await con.QueryAsync<string>("SELECT Name FROM Books");
        Console.WriteLine("Authors:");
        foreach (var author in authors)
        {
            Console.WriteLine(author);
        }


        var categories = await con.QueryAsync<string>("SELECT Name FROM Categories");
        Console.WriteLine("\nCategories:");
        foreach (var category in categories)
        {
            Console.WriteLine(category);
        }
    }
}