using System.Runtime.CompilerServices;
using System.Xml.Serialization;
using NLog;
string path = Directory.GetCurrentDirectory() + "//nlog.config";

// create instance of Logger
var logger = LogManager.Setup().LoadConfigurationFromFile(path).GetCurrentClassLogger();
bool Running = true;
logger.Info("Program started");

while (Running)
{
  Console.WriteLine("1) Display all blogs");
  Console.WriteLine("2) Add a blog");
  Console.WriteLine("3) Create a post");
  Console.WriteLine("4) Display posts");
  Console.WriteLine("5) Exit");

  string? choice = Console.ReadLine();
  logger.Info("User choice: {Choice}", choice);

  var db = new DataContext();



  if (choice == "1")
  {
    // Display all Blogs from the database
    var query = db.Blogs.OrderBy(b => b.Name);
    var count = db.Blogs.Count();
    Console.WriteLine($"{count} blogs were found:");

    foreach (var item in query)
    {
      Console.WriteLine(item.Name);
    }
  }
  else if (choice == "2")
  {
    // Create and save a new Blog
    Console.Write("Enter a name for a new Blog: ");
    var name = Console.ReadLine();
    if (name == "")
    {
      Console.WriteLine("Cannot be blank");
    }
    else
    {
      var blog = new Blog { Name = name };
      db.AddBlog(blog);
      logger.Info("Blog added - {name}", name);
    }
  }
  else if (choice == "3")
  {
    var query = db.Blogs.OrderBy(b => b.BlogId);//display all Blogs from the database
    if (query.Any())//checks if any blogs exist before running
    {
      Console.WriteLine("Select a blog number to add a post to:");
      foreach (var item in query)// loops through each blog in the query
      {
        Console.WriteLine($"{item.BlogId}: {item.Name}");
      }
      Console.WriteLine("Enter blog ID:");
      string? blogChoice = Console.ReadLine();
      if (int.TryParse(blogChoice, out int blogId))//tries to convert input to number, runs if it can
      {
        var selectedBlog = query.FirstOrDefault(b => b.BlogId == blogId);//finds blog by id from input
        if (selectedBlog != null)
        {
          Console.WriteLine("Enter a post title:");
          var title = Console.ReadLine();
          while (title == "")//validates that the title is not blank
          {
            Console.WriteLine("Title cannot be blank");
            Console.WriteLine("Enter a post title:");
            title = Console.ReadLine();
          }
          Console.WriteLine("Enter post content:");
          var content = Console.ReadLine();
          var post = new Post { Title = title, Content = content, BlogId = selectedBlog.BlogId };//creates new instance of a post
          db.AddPost(post);//adds post to the database
          logger.Info("Post added - {Title}", title);
        }
        else
        {
          Console.WriteLine("Please enter a valid id");
        }
      }
      else
      {
        Console.WriteLine("Please enter a valid number");
      }
    }
  }
  else if (choice == "4")
  {
    
    var query = db.Blogs.OrderBy(b => b.BlogId);//display all Blogs from the database
    if (query.Any())//checks if any blogs exist before running
    {
      Console.WriteLine("Select a blog number to display");
      foreach (var item in query)//loops through each blog in the query
      {
        Console.WriteLine($"{item.BlogId}: {item.Name}");
      }
      Console.WriteLine("0) Display All Posts");
      Console.WriteLine("Enter blog ID:");
      string? blogChoice = Console.ReadLine();
      if (int.TryParse(blogChoice, out int blogId))//tries to convert input to number, runs if it can
      {
        if (blogId == 0)
        {
          var allPosts = db.Posts.ToList();//ToList() just resolves the query before attempting the one below
          //had to do a little digging to figure out how to get this to work
          //https://learn.microsoft.com/en-us/dotnet/api/system.linq.enumerable.tolist?view=net-9.0
          if (allPosts.Any())
          {
            Console.WriteLine("All posts:");
            foreach (var post in allPosts)//loops through each post in the list
            {
              var blogForPost = db.Blogs.FirstOrDefault(b => b.BlogId == post.BlogId);//looks for the link between a post and the blog id it belongs to which gives it access to the name
              if (blogForPost != null)
              {
                Console.WriteLine($"Blog: {blogForPost.Name}");
                Console.WriteLine($"Title: {post.Title}");
                Console.WriteLine($"Content: {post.Content}");
                Console.WriteLine();
              }
            }
          }
          else
          {
            Console.WriteLine("No posts");
          }
        }
        else
        {
          var selectedBlog = query.FirstOrDefault(b => b.BlogId == blogId);//finds blog by id from input
          if (selectedBlog != null)
          {
            var posts = db.Posts.Where(p => p.BlogId == blogId);//finds post by blog id
            if (posts.Any())
            {

              Console.WriteLine($"Posts for {selectedBlog.Name}:");
              foreach (var post in posts)
              {
                Console.WriteLine($"Title: {post.Title}");
                Console.WriteLine($"Content: {post.Content}");
                Console.WriteLine();
              }
            }
          }
          else
          {
            Console.WriteLine("Please enter a valid id");
          }
        }

      }
      else
      {
        Console.WriteLine("Please enter a valid number");
      }
    }
  }
  if (choice == "5")
  {
    Running = false;
  }

  logger.Info("Program ended");
}