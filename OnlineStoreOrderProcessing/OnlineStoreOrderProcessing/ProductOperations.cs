using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineStoreOrderProcessing
{
    public static class ProductOperations
    {
        public static List<Product> SearchProducts(List<Product> products, Func<Product, bool> condition)
        {
            List<Product> result = new List<Product>();
            foreach (Product p in products)
            {
                if (condition(p))
                    result.Add(p);
            }
            return result;
        }

        public static void PrintReport(List<Product> products, Action<Product> action)
        {
            foreach (Product p in products)
            {
                action(p);
            }
        }

        // Func<Product, string> عشان بنحول كل منتج لقيمة تانية (string) وبنرجعها
        public static List<string> TransformProducts(List<Product> products, Func<Product, string> transform)
        {
            List<string> result = new List<string>();
            foreach (Product p in products)
            {
                result.Add(transform(p));
            }
            return result;
        }

        public static List<Product> FilterProducts(List<Product> products, Predicate<Product> condition)
        {
            List<Product> result = new List<Product>();
            foreach (Product p in products)
            {
                if (condition(p))
                    result.Add(p);
            }
            return result;
        }
    }
}
