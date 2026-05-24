using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Razor.TagHelpers;

namespace Kletsinan.Helpers
{
    [HtmlTargetElement("date-pagination")]
    public class DatePaginationTagHelper : TagHelper
    {
        [HtmlAttributeName]
        public IEnumerable<DateTime> Dates { get; set; }

        [HtmlAttributeName]
        public DateTime Active { get; set; }

        [HtmlAttributeName]
        public string Action { get; set; }

        [HtmlAttributeName]
        public string Controller { get; set; }

        [HtmlAttributeName(DictionaryAttributePrefix = "route-")]
        public Dictionary<string, string> RouteValues { get; set; } = new();

        public override void Process(
            TagHelperContext context,
            TagHelperOutput output)
        {
            output.TagName = "nav";

            var ul = new TagBuilder("ul");

            ul.AddCssClass("pagination");

            foreach (var date in Dates)
            {
                var li = new TagBuilder("li");

                li.AddCssClass("page-item");

                if (date.Date == Active.Date)
                    li.AddCssClass("active");

                if (date.Date == DateTime.Today)
                    li.AddCssClass("blue lighten-4");

                var a = new TagBuilder("a");

                a.AddCssClass("page-link");

                var url =
                    $"/{Controller}/{Action}?date={date:yyyy-MM-dd}";

                foreach (var route in RouteValues)
                {
                    url += $"&{route.Key}={route.Value}";
                }

                a.Attributes["href"] = url;

                a.InnerHtml.Append(date.ToString("dd.MM"));

                li.InnerHtml.AppendHtml(a);

                ul.InnerHtml.AppendHtml(li);
            }

            output.Content.AppendHtml(ul);
        }
    }
}
