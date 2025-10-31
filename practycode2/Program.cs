
using practycode2;
using System.Text.RegularExpressions;
using System.Xml;

var html = await Load("https://forum.netfree.link:20907");
var cleanHtml = new Regex("\\s").Replace(html, " ");
var htmlLines = new Regex("<(.*?)>").Split(cleanHtml).Where(s => s.Length > 0).ToList();
async Task<string> Load(string url)
{
    HttpClient client = new HttpClient();
    var response = await client.GetAsync(url);
    var html = await response.Content.ReadAsStringAsync();
    return html;
}

HtmlElement ParseHtml(List<string>htmlLines)
{
    HtmlElement htmlElementRoot = new HtmlElement { Name = "root", Children = new List<HtmlElement>() };
    HtmlElement current = htmlElementRoot;

    foreach (string line in htmlLines)
    {
        string word = line.Split(' ')[0];

        if (word == "html/")
            break;
        if (word.StartsWith("/"))
        {
            if(current.Parent != null)
                current = current.Parent;
            continue;
        }
        if (HtmlHelper.Instance.Html1.Contains(word))
        {
            HtmlElement child = new HtmlElement
            {
                Name = word,
                Parent = current,
                Children = new List<HtmlElement>(),
                Attributes = new List<string>(),
                Classes = new List<string>()
            };
            var attrRegex = new Regex(@"([^\s=]+)=""([^""]*)""");
            var matches = attrRegex.Matches(line);

            foreach (Match match in matches)
            {
                string key = match.Groups[1].Value;
                string value = match.Groups[2].Value;

                if (key == "class")
                    child.Classes = value.Split(' ').ToList();
                else if (key == "id")
                    child.Id = value;
                else
                    child.Attributes.Add($"{key}=\"{value}\"");
            }

            current.Children.Add(child);

            bool selfClosing = line.EndsWith("/") || HtmlHelper.Instance.Html2.Contains(word);
            if (!selfClosing)
                current = child;

            continue;
        }
        current.InnerHtml = line;
    }
    return htmlElementRoot;
}
HtmlElement root = ParseHtml(htmlLines);
var result = root.FindBySelector(Selector.Convert("li.nav-item a span"));
foreach(var child in result)
{
    Console.WriteLine(child.Name);
}

