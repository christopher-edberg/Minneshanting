using Template_Task_3.DemoClasses;

namespace Template_Task_3
{
    internal class CustomerQueues
    {
        private Queue<Customer> _customerQueue;

        public Queue<Customer> CustomerQueue
        {
            get { return _customerQueue; }
        }

        public CustomerQueues()
        {
            _customerQueue = new Queue<Customer>();
        }
        // Queue: FIFO — kunder betjänas i den ordning de ställde sig i kön
    }
}