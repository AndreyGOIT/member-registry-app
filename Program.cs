using MemberRegistryApp.Models;
using MemberRegistryApp.Services;

var service = new MemberService();

bool running = true;

while (running)
{
    Console.WriteLine("\n=== MEMBER REGISTRY ===");
    Console.WriteLine("1 - Add member");
    Console.WriteLine("2 - Show members");
    Console.WriteLine("3 - Delete member");
    Console.WriteLine("4 - Update member");
    Console.WriteLine("0 - Exit");

    Console.Write("Select: ");
    var choice = Console.ReadLine();

    switch (choice)
    {
        case "1":

            var member = new Member();

            Console.Write("First name: ");
            member.FirstName = Console.ReadLine() ?? "";

            Console.Write("Last name: ");
            member.LastName = Console.ReadLine() ?? "";

            Console.Write("Address: ");
            member.Address = Console.ReadLine() ?? "";

            Console.Write("Postal code: ");
            member.PostalCode = Console.ReadLine() ?? "";

            Console.Write("Phone: ");
            member.Phone = Console.ReadLine() ?? "";

            Console.Write("Email: ");
            member.Email = Console.ReadLine() ?? "";

            member.MembershipStartDate = DateTime.Now;

            await service.CreateMember(member);

            Console.WriteLine("Member added.");
            break;

        case "2":

            var members = await service.GetAllMembers();

            foreach (var m in members)
            {
                Console.WriteLine(
                    $"{m.Id} | {m.FirstName} {m.LastName} | {m.Email}");
            }

            break;

        case "3":

            Console.Write("Enter member ID to delete: ");
            var id = Console.ReadLine();

            if (!string.IsNullOrEmpty(id))
            {
                await service.DeleteMember(id);
                Console.WriteLine("Member deleted.");
            }

            break;

        case "4":

            Console.Write("Enter member ID to update: ");
            var updateId = Console.ReadLine();

            if (!string.IsNullOrEmpty(updateId))
            {
                var updatedMember = new Member();

                updatedMember.Id = updateId;

                Console.Write("First name: ");
                updatedMember.FirstName = Console.ReadLine() ?? "";

                Console.Write("Last name: ");
                updatedMember.LastName = Console.ReadLine() ?? "";

                Console.Write("Address: ");
                updatedMember.Address = Console.ReadLine() ?? "";

                Console.Write("Postal code: ");
                updatedMember.PostalCode = Console.ReadLine() ?? "";

                Console.Write("Phone: ");
                updatedMember.Phone = Console.ReadLine() ?? "";

                Console.Write("Email: ");
                updatedMember.Email = Console.ReadLine() ?? "";

                updatedMember.MembershipStartDate = DateTime.Now;

                await service.UpdateMember(updateId, updatedMember);

                Console.WriteLine("Member updated.");
            }

            break;

        case "0":
            running = false;
            break;
    }
}

/*--------- Create + Read ----------*/
// using MongoDB.Bson;
// using MongoDB.Driver;

// var client = new MongoClient("mongodb://localhost:27017");
// var database = client.GetDatabase("memberdb");
// var collection = database.GetCollection<BsonDocument>("members");

// var doc = new BsonDocument
// {
//     { "firstName", "Andy" },
//     { "lastName", "Erokhin" }
// };

// await collection.InsertOneAsync(doc);

// var list = await collection.Find(new BsonDocument()).ToListAsync();

// foreach (var item in list)
// {
//     Console.WriteLine(item);
// }