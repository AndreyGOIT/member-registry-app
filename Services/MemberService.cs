using MongoDB.Driver;
using MemberRegistryApp.Models;

namespace MemberRegistryApp.Services;

public class MemberService
{
    private readonly IMongoCollection<Member> _members;

    public MemberService()
    {
        var client = new MongoClient("mongodb://localhost:27017");

        var database = client.GetDatabase("memberdb");

        _members = database.GetCollection<Member>("members");
    }

    // CREATE
    public async Task CreateMember(Member member)
    {
        await _members.InsertOneAsync(member);
    }

    // READ
    public async Task<List<Member>> GetAllMembers()
    {
        return await _members.Find(_ => true).ToListAsync();
    }

    // UPDATE
    public async Task UpdateMember(string id, Member updatedMember)
    {
        await _members.ReplaceOneAsync(m => m.Id == id, updatedMember);
    }

    // DELETE
    public async Task DeleteMember(string id)
    {
        await _members.DeleteOneAsync(m => m.Id == id);
    }
}