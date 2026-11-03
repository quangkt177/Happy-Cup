using System;
using System.Linq.Expressions;

namespace Models;

public static class CoffeeCatalog
{
    // Match category names instead of database-specific category IDs.
    public static Expression<Func<Category, bool>> Categories => c =>
        c.IsActive && (c.CategoryName.ToLower().Contains("cà phê") ||
                       c.CategoryName.ToLower().Contains("coffee") ||
                       c.CategoryName.ToLower().Contains("espresso"));

    public static Expression<Func<Product, bool>> Products => p =>
        p.IsAvailable && p.Category.IsActive &&
        (p.Category.CategoryName.ToLower().Contains("cà phê") ||
         p.Category.CategoryName.ToLower().Contains("coffee") ||
         p.Category.CategoryName.ToLower().Contains("espresso"));
}
