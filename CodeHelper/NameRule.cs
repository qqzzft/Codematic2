using System;

namespace Maticsoft.CodeHelper
{
    public class NameRule
    {
        public static string GetModelClass(string tabName, Maticsoft.CmConfig.DbSettings dbset)
        {
            if (dbset == null)
            {
                return tabName;
            }
            return dbset.ModelPrefix + TabNameRuled(tabName, dbset) + dbset.ModelSuffix;
        }

        public static string GetBLLClass(string tabName, Maticsoft.CmConfig.DbSettings dbset)
        {
            if (dbset == null)
            {
                return tabName;
            }
            return dbset.BLLPrefix + TabNameRuled(tabName, dbset) + dbset.BLLSuffix;
        }

        public static string GetDALClass(string tabName, Maticsoft.CmConfig.DbSettings dbset)
        {
            if (dbset == null)
            {
                return tabName;
            }
            return dbset.DALPrefix + TabNameRuled(tabName, dbset) + dbset.DALSuffix;
        }

        private static string TabNameRuled(string tabName, Maticsoft.CmConfig.DbSettings dbset)
        {
            if (string.IsNullOrEmpty(tabName))
            {
                return tabName;
            }

            string newTabName = tabName;

            if (!string.IsNullOrEmpty(dbset.ReplacedOldStr))
            {
                newTabName = newTabName.Replace(dbset.ReplacedOldStr, dbset.ReplacedNewStr);
            }

            if (string.IsNullOrEmpty(dbset.TabNameRule))
            {
                return newTabName;
            }

            switch (dbset.TabNameRule.ToLowerInvariant())
            {
                case "lower":
                    return newTabName.ToLowerInvariant();
                case "upper":
                    return newTabName.ToUpperInvariant();
                case "firstupper":
                    if (newTabName.Length == 0)
                    {
                        return newTabName;
                    }
                    if (newTabName.Length == 1)
                    {
                        return newTabName.ToUpperInvariant();
                    }
                    return char.ToUpperInvariant(newTabName[0]) + newTabName.Substring(1);
                case "same":
                default:
                    return newTabName;
            }
        }
    }
}
