using ModelContextProtocol.Client;

var clientTransport = new StdioClientTransport(new StdioClientTransportOptions
{
    Name = "TodoClient",
    Command = "dotnet",
    Arguments = ["run", "--project", "/Users/deepakpalkar/Work/MCP/TodoMcpServer"]
});

await using var client = await McpClient.CreateAsync(clientTransport);

// 1. List tools
var tools = await client.ListToolsAsync();
Console.WriteLine("=== Available Tools ===");
foreach (var tool in tools)
    Console.WriteLine($"  - {tool.Name}: {tool.Description}");

// 2. Add some TODOs
Console.WriteLine("\n=== Adding TODOs ===");
var add1 = await client.CallToolAsync("add_todo", new Dictionary<string, object?>
{
    ["title"] = "Buy groceries",
    ["description"] = "Milk, eggs, bread"
});
Console.WriteLine(add1.Content[0]);

var add2 = await client.CallToolAsync("add_todo", new Dictionary<string, object?>
{
    ["title"] = "Learn MCP",
    ["description"] = "Build a server and client in C#"
});
Console.WriteLine(add2.Content[0]);

// 3. List all TODOs
Console.WriteLine("\n=== All TODOs ===");
var list = await client.CallToolAsync("list_todos", new Dictionary<string, object?>());
Console.WriteLine(list.Content[0]);

// 4. Complete the first TODO (ID will be 2 based on your store's counter starting at 1)
Console.WriteLine("\n=== Completing TODO ===");
var complete = await client.CallToolAsync("complete_todo", new Dictionary<string, object?>
{
    ["id"] = 2
});
Console.WriteLine(complete.Content[0]);

// 5. List again to see the change
Console.WriteLine("\n=== TODOs After Completing ===");
var list2 = await client.CallToolAsync("list_todos", new Dictionary<string, object?>());
Console.WriteLine(list2.Content[0]);

// 6. Delete a TODO
Console.WriteLine("\n=== Deleting TODO ===");
var delete = await client.CallToolAsync("delete_todo", new Dictionary<string, object?>
{
    ["id"] = 2
});
Console.WriteLine(delete.Content[0]);

// 7. Final list
Console.WriteLine("\n=== Final TODOs ===");
var finalList = await client.CallToolAsync("list_todos", new Dictionary<string, object?>());
Console.WriteLine(finalList.Content[0]);