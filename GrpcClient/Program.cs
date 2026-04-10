// See https://aka.ms/new-console-template for more information
using Grpc.Net.Client;
using GrpcServer;

// var input = new HelloRequest
// {
//     Name = "Karan"
// };
// var channel = GrpcChannel.ForAddress("http://localhost:5077");
// var client = new Greeter.GreeterClient(channel);
// var reply = await client.SayHelloAsync(input);
// Console.WriteLine(reply.Message);

var channel = GrpcChannel.ForAddress("http://localhost:5077");
var CustomerClient = new Customer.CustomerClient(channel);
var customerRequested = new CustomerLookupModel{UserId = 2};
var customer = await CustomerClient.GetCustomerInfoAsync(customerRequested);
Console.WriteLine(customer);
Console.ReadLine();