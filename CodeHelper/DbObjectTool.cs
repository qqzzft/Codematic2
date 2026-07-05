namespace Maticsoft.CodeHelper
{
    public class DbObjectTool
    {
        public static string DefaultValToCS(string defaultVal)
        {
            if (string.IsNullOrEmpty(defaultVal))
            {
                return defaultVal;
            }

            if (defaultVal.StartsWith("N'", System.StringComparison.Ordinal))
            {
                return defaultVal.Substring(2, defaultVal.Length - 3);
            }

            return defaultVal;
        }
    }
}
