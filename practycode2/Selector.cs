using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace practycode2
{
    public class Selector
    {
        public string TagName { get; set; }
        public string Id { get; set; }
        public List<string> Classes { get; set; }= new List<string>();
        public Selector parent { get; set; }
        public Selector child { get; set; }

        public static Selector Convert(string search)
        {
            string[] level = search.Split(' ');
            Selector root = null;
            Selector current = null;
            foreach (string tag in level)
            {
                var matches = Regex.Matches(tag, @"([.#]?[^.#]+)")
                   .Select(m => m.Value)
                   .ToArray();

                Selector selector = new Selector();

                foreach (var part in matches)
                {
                    if (part.StartsWith("#"))
                        selector.Id = part.Substring(1);
                    else if (part.StartsWith("."))
                        selector.Classes.Add(part.Substring(1));
                    else
                    { 
                        if (HtmlHelper.Instance.Html1.Contains(part))
                            selector.TagName = part;
                    }
                }
                if (root == null)
                {
                    root = selector;
                    current = root;
                }
                else
                {
                    current.child = selector;
                    selector.parent = current;
                    current = selector;
                }
            }
            return root;
        }           
    }
}

