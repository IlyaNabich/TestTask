namespace Kleverens_test_zadanie2;

using NUnit.Framework;
using System.Collections.Generic;
using System.Threading.Tasks;

[TestFixture]
public class ServerTests
{
    [SetUp]
    public void Setup()
    {
        // чтобы тесты не меняли значения 
        var current = Server.GetCount();
        Server.AddToCount(-current);
    }

    [Test]
    public void GetCount_InitialState_ReturnsZero()
    {
        Assert.That(Server.GetCount(), Is.EqualTo(0));
    }

    [Test]
    public void AddToCount_SingleWrite_UpdatesValue()
    {
        Server.AddToCount(5);
        Assert.That(Server.GetCount(), Is.EqualTo(5));
    }

    [Test]
    public async Task Server_ParallelLoad()
    {
        var writersCount = 50;
        var operationsPerWriter = 1000;
        var readersCount = 100;

        List<Task> tasks = new List<Task>();

        
        for (int i = 0; i < writersCount; i++)
        {
            tasks.Add(Task.Run(() =>
            {
                for (int j = 0; j < operationsPerWriter; j++)
                {
                    Server.AddToCount(1);
                }
            }));
        }

        
        for (int i = 0; i < readersCount; i++)
        {
            tasks.Add(Task.Run(() =>
            {
                for (int j = 0; j < 500; j++)
                {
                    int currentCount = Server.GetCount();
                    Assert.That(currentCount, Is.GreaterThanOrEqualTo(0));
                }
            }));
        }

        
        await Task.WhenAll(tasks);
        
        var expectedTotal = writersCount * operationsPerWriter;
        Assert.That(Server.GetCount(), Is.EqualTo(expectedTotal));
    }
}

