using System.Xml.Linq;

namespace RedditApp.Helpers
{
    public class DataHelper
    {
        private static readonly object fileLock = new object();

        public static string USER
        {
            get
            {
                var xdoc = XElement.Load(PathHelper.PathSettings);
                var group = xdoc.Elements("security");

                foreach (XElement elem in group.Descendants())
                {
                    if (elem.Name == "setting" && elem.Attribute("name").Value == "USER")
                        return elem.Value;
                }

                throw new Exception("USER");
            }
        }

        public static string PASS
        {
            get
            {
                var xdoc = XElement.Load(PathHelper.PathSettings);
                var group = xdoc.Elements("security");
                
                foreach (XElement elem in group.Descendants())
                {
                    if (elem.Name == "setting" && elem.Attribute("name").Value == "PASS")
                        return elem.Value;
                }

                throw new Exception("PASS");
            }
        }
    }
}
