using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Xml;

namespace Maticsoft.CodeHelper
{
    public static class Language
    {
        private static readonly Dictionary<string, Hashtable> _cache = 
            new Dictionary<string, Hashtable>(StringComparer.OrdinalIgnoreCase);
        private static readonly object _lockObj = new object();

        public static Hashtable LoadFromCfg(string filename)
        {
            if (string.IsNullOrEmpty(filename))
            {
                return new Hashtable();
            }

            string languageSet = Maticsoft.CmConfig.AppConfig.GetSettings().Language;
            string cacheKey = languageSet + "|" + filename;

            if (_cache.TryGetValue(cacheKey, out Hashtable cached))
            {
                return cached;
            }

            lock (_lockObj)
            {
                if (_cache.TryGetValue(cacheKey, out cached))
                {
                    return cached;
                }

                try
                {
                    string cfgPath = Path.Combine(
                        Path.Combine(AppDomain.CurrentDomain.BaseDirectory.TrimEnd('\\'), "language"),
                        Path.Combine(languageSet, filename));

                    Hashtable lanlist = new Hashtable();

                    XmlDocument doc = new XmlDocument();
                    doc.Load(cfgPath);
                    XmlElement root = doc.DocumentElement;
                    foreach (XmlNode node in root.ChildNodes)
                    {
                        if (node.Attributes != null && node.Attributes["key"] != null && node.Attributes["value"] != null)
                        {
                            lanlist.Add(node.Attributes["key"].Value, node.Attributes["value"].Value);
                        }
                    }

                    _cache[cacheKey] = lanlist;
                    return lanlist;
                }
                catch (Exception ex)
                {
                    throw new Exception("Load language file fail:" + ex.Message);
                }
            }
        }

        public static void ClearCache()
        {
            lock (_lockObj)
            {
                _cache.Clear();
            }
        }
    }
}
