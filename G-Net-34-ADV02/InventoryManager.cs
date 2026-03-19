using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_Net_34_ADV02
{
    
    public class InventoryManager
    {
        #region Task 1
        public static List<Product> SearchProducts(List<Product> products, Func<Product, bool> filter)
        {
            List<Product> results = new List<Product>();
            foreach (var product in products)
            {
                if (filter(product))
                {
                    results.Add(product);
                }
            }
            return results;
        }
        /* Used 'Func<Product, bool>' delegate because:
           1. It takes a 'Product' as an input parameter.
           2. It returns a 'bool' (true/false) which is perfect for filtering/conditions.
           3. It makes the method generic and "Open/Closed", allowing any future filter 
              without changing this method's code.
        */
        #endregion

        #region Task 3.1
        
        public static void PrintReport(List<Product> products, Action<Product> action)
        {
            foreach (var product in products)
            {
               
                action(product);
            }
        }
        /* Submission Note:We used 'Action<Product>' here because:
          1. An Action is a delegate that returns 'void'.
          2. It is used when we want to perform an operation (like printing)
             on the object rather than calculating a value or a condition.
       */

        #endregion

        #region Task3.2
        public static List<string> TransformProducts(List<Product> products, Func<Product, string> transformer)
        {
            List<string> results = new List<string>();
            foreach (var product in products)
            {
                
                results.Add(transformer(product));
            }
            return results;
        }
        /* Submission Note: We used 'Func<Product, string>' here because:
            1. It takes a 'Product' as an input parameter.
            2. It returns a 'string', which is what we want after transforming the product.
            3. It allows us to define any transformation logic we want without changing this method's code.
        */
        #endregion

        #region Task 3.3
        public static List<Product> FilterProducts(List<Product> products, Predicate<Product> condition)
        {
            List<Product> results = new List<Product>();
            foreach (var product in products)
            {
                if (condition(product))
                {
                    results.Add(product);
                }
            }
            return results;
        }
        /* Submission Note: We used 'Predicate<Product>' here because:
            1. A Predicate is a delegate that returns a 'bool' and takes one parameter (in this case, a Product).
            2. It is specifically designed for conditions and filtering, making it semantically clear that this method is for filtering products based on a condition.
            3. It enhances code readability and intent, as it clearly indicates that the method is evaluating a condition on the products.
        */
        #endregion
    }
}
