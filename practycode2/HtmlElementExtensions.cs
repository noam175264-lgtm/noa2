using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace practycode2
{
    public static class HtmlElementExtensions
    {
        public static List<HtmlElement> FindBySelector(this HtmlElement element, Selector selector)
        {
            var results = new HashSet<HtmlElement>();
            FindBySelectorRecursive(element, selector, results);
            return results.ToList();
        }
        private static void FindBySelectorRecursive(HtmlElement element, Selector selector, HashSet<HtmlElement> results)
        {
            if (selector == null)
                return;
            var descendants = element.Descendants();
            var matchingElements = descendants.Where(e =>
                (string.IsNullOrEmpty(selector.TagName) || e.Name == selector.TagName) &&
                (string.IsNullOrEmpty(selector.Id) || e.Id.ToString() == selector.Id) &&
                (!selector.Classes.Any() || selector.Classes.All(cls => e.Classes.Contains(cls)))
            ).ToList();


            if (selector.child == null)
            {
                foreach (var el in matchingElements)
                    results.Add(el);
            }
            else
            {
                foreach (var el in matchingElements)
                    FindBySelectorRecursive(el, selector.child, results);
            }
        }
    }
}
