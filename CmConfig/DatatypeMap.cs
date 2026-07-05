using System;
using System.Collections.Generic;
using System.Collections;
using System.Xml;
using System.IO;

namespace Maticsoft.CmConfig
{
    public static class DatatypeMap
    {
        private static readonly Dictionary<string, Dictionary<string, string>> _cache = 
            new Dictionary<string, Dictionary<string, string>>(StringComparer.OrdinalIgnoreCase);
        private static readonly object _lockObj = new object();

        private static string GetCacheKey(string filename, string typeName)
        {
            return (filename ?? string.Empty) + "|" + (typeName ?? string.Empty);
        }

        private static Dictionary<string, string> LoadFromFile(string filename, string typeName)
        {
            Dictionary<string, string> result = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            XmlDocument doc = new XmlDocument();
            doc.Load(filename);
            XmlNode xmldata = doc.SelectSingleNode("Map/" + typeName);
            if (xmldata != null)
            {
                foreach (XmlNode node in xmldata.ChildNodes)
                {
                    if (node.Attributes != null && node.Attributes["key"] != null && node.Attributes["value"] != null)
                    {
                        string key = node.Attributes["key"].Value;
                        string value = node.Attributes["value"].Value;
                        result[key] = value;
                    }
                }
            }
            return result;
        }

        private static Dictionary<string, string> GetOrLoad(string filename, string typeName)
        {
            string cacheKey = GetCacheKey(filename, typeName);
            
            if (_cache.TryGetValue(cacheKey, out Dictionary<string, string> cached))
            {
                return cached;
            }

            lock (_lockObj)
            {
                if (_cache.TryGetValue(cacheKey, out cached))
                {
                    return cached;
                }

                Dictionary<string, string> result = LoadFromFile(filename, typeName);
                _cache[cacheKey] = result;
                return result;
            }
        }

        #region LoadFromCfg

        public static Hashtable LoadFromCfg(XmlDocument doc, string typeName)
        {
            try
            {
                Hashtable list = new Hashtable();
                XmlNode xmldata = doc.SelectSingleNode("Map/" + typeName);
                if (xmldata != null)
                {
                    foreach (XmlNode node in xmldata.ChildNodes)
                    {
                        if (node.Attributes != null && node.Attributes["key"] != null && node.Attributes["value"] != null)
                        {
                            list.Add(node.Attributes["key"].Value, node.Attributes["value"].Value);
                        }
                    }
                }
                return list;
            }
            catch (Exception ex)
            {
                throw new Exception("Load DatatypeMap file fail:" + ex.Message);
            }
        }

        public static Hashtable LoadFromCfg(string filename, string xpathTypeName)
        {
            try
            {
                Dictionary<string, string> dict = GetOrLoad(filename, xpathTypeName);
                Hashtable list = new Hashtable();
                foreach (var kvp in dict)
                {
                    list.Add(kvp.Key, kvp.Value);
                }
                return list;
            }
            catch (Exception ex)
            {
                throw new Exception("Load DatatypeMap file fail:" + ex.Message);
            }
        }

        public static string GetValueFromCfg(string filename, string xpathTypeName, string key)
        {
            try
            {
                Dictionary<string, string> dict = GetOrLoad(filename, xpathTypeName);
                if (dict.TryGetValue(key, out string value))
                {
                    return value;
                }
                return string.Empty;
            }
            catch (Exception ex)
            {
                throw new Exception("Load DatatypeMap file fail:" + ex.Message);
            }
        }

        #endregion

        #region SaveCfg

        public static bool SaveCfg(string filename, string nodeText, Hashtable list)
        {
            try
            {
                XmlDocument xmldoc = new XmlDocument();
                XmlNode xmlnode = xmldoc.CreateNode(XmlNodeType.XmlDeclaration, "", "");
                xmldoc.AppendChild(xmlnode);

                XmlElement root = xmldoc.CreateElement("", nodeText, "");
                xmldoc.AppendChild(root);
                foreach (DictionaryEntry de in list)
                {
                    XmlElement xml = xmldoc.CreateElement("", nodeText, "");

                    XmlAttribute xmlKey = xmldoc.CreateAttribute("key");
                    xmlKey.Value = de.Key.ToString();
                    xml.Attributes.Append(xmlKey);

                    XmlAttribute xmlValue = xmldoc.CreateAttribute("value");
                    xmlValue.Value = de.Value.ToString();
                    xml.Attributes.Append(xmlValue);
                    root.AppendChild(xml);
                }

                xmldoc.Save(filename);

                lock (_lockObj)
                {
                    List<string> keysToRemove = new List<string>();
                    foreach (string cacheKey in _cache.Keys)
                    {
                        if (cacheKey.StartsWith(filename + "|", StringComparison.OrdinalIgnoreCase))
                        {
                            keysToRemove.Add(cacheKey);
                        }
                    }
                    foreach (string k in keysToRemove)
                    {
                        _cache.Remove(k);
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("Save DatatypeMap file fail:" + ex.Message);
            }
        }

        #endregion

        public static void ClearCache()
        {
            lock (_lockObj)
            {
                _cache.Clear();
            }
        }
    }
}
