using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ElSheemyCoaching.Controllers;

[Authorize(Roles = "Admin,Coach")]
[Route("LearningErrors")]
public class LearningErrorsController : Controller
{
    [HttpGet("")]
    public IActionResult Index()
    {
        return View();
    }

    [HttpPost("age")]
    [ValidateAntiForgeryToken]
    public IActionResult TestAge(string? age)
    {
        if (!int.TryParse(age, out _))
        {
            Sentry.SentrySdk.CaptureException(
                new FormatException("Learning test input error: age must be a whole number."));
            Response.StatusCode = StatusCodes.Status400BadRequest;
            ViewData["Result"] = "Invalid age input reported to Fix Assistant.";
            ViewData["Age"] = age;
            return View("Index");
        }

        ViewData["Result"] = "Age input is valid.";
        ViewData["Age"] = age;
        return View("Index");
    }

    [HttpPost("name")]
    [ValidateAntiForgeryToken]
    public IActionResult TestName(string? name)
    {
        if (string.IsNullOrWhiteSpace(name) || name.Any(character => !char.IsLetter(character) && !char.IsWhiteSpace(character)))
        {
            Sentry.SentrySdk.CaptureException(
                new ArgumentException("Learning test input error: name may contain letters and spaces only."));
            Response.StatusCode = StatusCodes.Status400BadRequest;
            ViewData["Result"] = "Invalid name input reported to Fix Assistant.";
            ViewData["Name"] = name;
            return View("Index");
        }

        ViewData["Result"] = "Name input is valid.";
        ViewData["Name"] = name;
        return View("Index");
    }

    [HttpPost("server-error")]
    [ValidateAntiForgeryToken]
    public IActionResult TriggerServerError()
    {
        Sentry.SentrySdk.CaptureException(
            new InvalidOperationException("Learning test error: manually triggered server failure."));
        Response.StatusCode = StatusCodes.Status500InternalServerError;
        ViewData["Result"] = "Test server error reported to Fix Assistant.";
        return View("Index");
    }
}
