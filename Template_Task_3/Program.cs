using System.Reflection.Metadata.Ecma335;
using System.Xml.Linq;
using Template_Task_3.DemoClasses;
using Template_Task_3.Helpers;


namespace Template_Task_3;

internal class Program
{
    static void Main(string[] args)
    {

        Dictionary.Dictionary.SeedProducts(Variables.products);
        UI.UI.MenuLoop();
    }
}
