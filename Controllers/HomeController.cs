using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MvcTodoAppNew.Models;
using System.Collections.Generic;
using System.Linq;
namespace MvcTodoAppNew.Controllers {

public class HomeController : Controller
{
    private static List<TaskItem> tasks = new List<TaskItem>
    {
        new TaskItem {Id=1, Title="Treaning MVC Design Pattern", IsComplete=false},
        new TaskItem {Id=2, Title="Treaning N-tier Architecture", IsComplete=false},
        new TaskItem {Id=3, Title="Treaning using git", IsComplete=false},

    };
    public IActionResult Index()
    {
        return View(tasks);
    }

    [HttpPost]
    public IActionResult AddTask(string title)
    {
        if (!string.IsNullOrEmpty(title))
        {
            int newId = tasks.Max(t => t.Id)+1;
            var newTask = new TaskItem{Id= newId, Title=title,IsComplete=false};
            tasks.Add(newTask);
        }
        return RedirectToAction("Index");
    }

    [HttpPost]

    public IActionResult CompleteTask(int id)
    {
        var task = tasks.FirstOrDefault(t => t.Id ==id);
        if(task != null)
           task.IsComplete=true;
        return RedirectToAction("Index");
    }

    [HttpPost]
    public IActionResult EditTask(int id, string newTask)
    {

            {
               var task = tasks.FirstOrDefault(t => t.Id == id);
               if(task !=null && !string.IsNullOrEmpty(newTask))
                {
                    task.Title = newTask;
                } 
            }  
    
      return RedirectToAction("Index"); 
    }
       
}
}

