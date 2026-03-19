using System.Reflection;

namespace RedditApp.Helpers
{
    public class PathHelper
    {
        public static string Root
        {
            get
            {
                string nd = Path.DirectorySeparatorChar.ToString();
                string application = Path.GetDirectoryName(Assembly.GetEntryAssembly().Location);
                string directory = Directory.GetParent(application).Parent.Parent.FullName;

#if DEBUG
                string rootPath = directory + nd;
#else
                string rootPath = application + nd;
#endif

                return rootPath;
            }
        }

        public static string PathSettings
        {
            get
            {
                string path = Root + "Data/settings.xml";

                return path;
            }
        }
    }
}
