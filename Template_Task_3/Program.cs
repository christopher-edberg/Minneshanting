using System.Reflection.Metadata.Ecma335;
using System.Xml.Linq;
using Template_Task_3.DemoClasses;
using Template_Task_3.Helpers;
using Template_Task_3.Logging;
using Template_Task_3.StackAndHeap;
using Template_Task_3.RecursionIteration.Iteration;

namespace Template_Task_3;

internal class Program : Log
{
    static void Main(string[] args)
    {

        Dictionary.Dictionary.SeedProducts(Variables.products);
        UI.UI.MenuLoop();
    }
}
