using System;
using System.Collections.Generic;
using System.Text;
using Template_Task_3.DemoClasses;

namespace Template_Task_3
{
    internal class HistoryOfSales
    {
		private Stack<Sale> _saleHistory;

		public Stack<Sale> SaleHistory
		{
			get { return _saleHistory; }
		}
		// Stack: LIFO — används för att kunna ångra den senaste försäljningen
		public HistoryOfSales()
		{
			_saleHistory = new Stack<Sale>();
		}
    }
}
