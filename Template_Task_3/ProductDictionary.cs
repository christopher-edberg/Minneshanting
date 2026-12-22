using Template_Task_3.DemoClasses;

namespace Template_Task_3
{
    internal class ProductDictionary
    {
        private Dictionary<string, Product> _products;

        public Dictionary<string, Product> Products
        {
            get { return _products; }
        }

        public ProductDictionary() { 
            _products = new Dictionary<string, Product>();
        }
        // Dictionary: snabb uppslagning av produkter via produktkod (key = kod, value = produkt)
        
    }
}