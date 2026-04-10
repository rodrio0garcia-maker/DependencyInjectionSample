using DependencyInjectionSample.Repositories;
using DependencyInjectionSample.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DependencyInjectionSample
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Dependencies inyectadas
            var sender = new EmailService();
            var connection = new MySQLConnection();
            var repository = new CustomerRepository(connection);
            var customerService = new CustomerService(repository);
            var communicationService = new CommunicationService(sender);

            var customers = customerService.GetCustomers();

            var message = "Message to broadcast to all customers";

            foreach (var customer in customers)
            {
                communicationService.SendMessage(customer, message);
            }
        }
    }
}
