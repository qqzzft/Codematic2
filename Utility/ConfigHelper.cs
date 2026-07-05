using System;
using System.Configuration;

namespace Maticsoft.Utility
{
    public sealed class ConfigHelper
    {
        public static string GetConfigString(string key)
        {
            if (string.IsNullOrEmpty(key))
            {
                return null;
            }
            return ConfigurationManager.AppSettings[key];
        }

        public static bool GetConfigBool(string key)
        {
            bool result;
            string cfgVal = GetConfigString(key);
            if (string.IsNullOrEmpty(cfgVal))
            {
                return false;
            }
            bool.TryParse(cfgVal, out result);
            return result;
        }

        public static decimal GetConfigDecimal(string key)
        {
            decimal result;
            string cfgVal = GetConfigString(key);
            if (string.IsNullOrEmpty(cfgVal))
            {
                return 0m;
            }
            decimal.TryParse(cfgVal, out result);
            return result;
        }

        public static int GetConfigInt(string key)
        {
            int result;
            string cfgVal = GetConfigString(key);
            if (string.IsNullOrEmpty(cfgVal))
            {
                return 0;
            }
            int.TryParse(cfgVal, out result);
            return result;
        }
    }
}
