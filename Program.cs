using System.Xml.Serialization;
using NLog;
string path = Directory.GetCurrentDirectory() + "//nlog.config";

// create instance of Logger
var logger = LogManager.Setup().LoadConfigurationFromFile(path).GetCurrentClassLogger();

logger.Info("Program started");

Console.WriteLine("1) Display all blogs");
Console.WriteLine("1) Add a blog");
Console.WriteLine("1) Create a post");
Console.WriteLine("1) Display posts");

string? choice = Console.ReadLine();
logger.Info("User choice: {Choice}", choice);

// Create and save a new Blog
Console.Write("Enter a name for a new Blog: ");
var name = Console.ReadLine();

var blog = new Blog { Name = name };

var db = new DataContext();
db.AddBlog(blog);
logger.Info("Blog added - {name}", name);

// Display all Blogs from the database
var query = db.Blogs.OrderBy(b => b.Name);

Console.WriteLine("All blogs in the database:");
foreach (var item in query)
{
  Console.WriteLine(item.Name);
}

if (choice == "1")
{

}
else if (choice == "2")
{

}
else if (choice == "3")
{

}
else if (choice == "4")
{
    
}

  logger.Info("Program ended");