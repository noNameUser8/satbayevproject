using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Text.RegularExpressions;

namespace Hotel.ATR.Web.First.Models
{
    
    public class BlockYandexBrowserAttribute : Attribute, IResourceFilter
    {
        private static readonly Regex _badBrowsersRegex = new(
    @"(YaBrowser|MSIE|Trident|Edge|Edg)",
    RegexOptions.IgnoreCase | RegexOptions.Compiled);

        public void OnResourceExecuting(ResourceExecutingContext context)
        {
            var userAgent = context.HttpContext.Request.Headers.UserAgent.ToString();

            if (!string.IsNullOrEmpty(userAgent) && _badBrowsersRegex.IsMatch(userAgent))
            {
                context.Result = new ContentResult
                {
                    Content = @"
                        <!DOCTYPE html>
                        <html>
                        <head>
                            <meta charset='utf-8'>
                            <title>Браузер не поддерживается</title>
                            <style>
                                body { font-family: Arial; text-align: center; margin-top: 100px; }
                                h1 { color: #d9534f; }
                            </style>
                        </head>
                        <body>
                            <h1>Этот браузер не поддерживается</h1>
                            <p>Пожалуйста, используйте современный браузер:</p>
                            <ul style='list-style:none; padding:0;'>
                                <li>Google Chrome</li>
                                <li>Mozilla Firefox</li>
                                <li>Microsoft Edge</li>
                                <li>Opera</li>
                            </ul>
                            <p><a href='https://browser-update.org/update.html'>Обновить браузер →</a></p>
                        </body>
                        </html>",
                    ContentType = "text/html",
                    StatusCode = 403
                };
            }
        }

        public void OnResourceExecuted(ResourceExecutedContext context)
        {
            
        }
    }
}