using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;
namespace practycode2
{

    public class HtmlHelper
    {
        
        private readonly static HtmlHelper _instance = new HtmlHelper();
        public static HtmlHelper Instance => _instance;

        public string[] Html1;
        public string[] Html2;
       
        
   
        private HtmlHelper()
        {
            try
            {
                string jsonText = File.ReadAllText("HtmlTags.json");
                Html1 = JsonSerializer.Deserialize<string[]>(jsonText);
                jsonText = File.ReadAllText("HtmlVoidTags.json");
                Html2 = JsonSerializer.Deserialize<string[]>(jsonText);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }
        }
    }
}
