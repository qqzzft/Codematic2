using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.IO;
using Maticsoft.CmConfig;
using Maticsoft.Utility;

namespace Maticsoft.CodeHelper
{
    public class CodeCommon
    {
        private static readonly string datatypefile = 
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory.TrimEnd('\\'), "DatatypeMap.cfg");

        private static readonly Dictionary<string, string> _dbParaHeadMap = 
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                { "SQL2000", "Sql" },
                { "SQL2005", "Sql" },
                { "SQL2008", "Sql" },
                { "SQL2012", "Sql" },
                { "Oracle", "Oracle" },
                { "MySQL", "MySql" },
                { "OleDb", "OleDb" },
                { "SQLite", "SQLite" }
            };

        private static readonly Dictionary<string, string> _dbParaDbTypeMap = 
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                { "SQL2000", "SqlDbType" },
                { "SQL2005", "SqlDbType" },
                { "SQL2008", "SqlDbType" },
                { "SQL2012", "SqlDbType" },
                { "Oracle", "OracleType" },
                { "MySQL", "MySqlDbType" },
                { "OleDb", "OleDbType" },
                { "SQLite", "DbType" }
            };

        private static readonly Dictionary<string, string> _procTypeConfigMap = 
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                { "SQL2000", "SQLDbType" },
                { "SQL2005", "SQLDbType" },
                { "SQL2008", "SQLDbType" },
                { "SQL2012", "SQLDbType" },
                { "Oracle", "OraDbType" },
                { "MySQL", "MySQLDbType" },
                { "OleDb", "OleDbDbType" },
                { "SQLite", "SQLiteType" }
            };

        private static readonly char[] hexDigits = 
            {'0', '1', '2', '3', '4', '5', '6', '7', '8', '9', 'A', 'B', 'C', 'D', 'E', 'F'};

        private static readonly char[] descSeparators = { ';', '，', ',' };

        #region 缩进间隔

        public static string Space(int num)
        {
            if (num <= 0)
            {
                return string.Empty;
            }
            return new string('\t', num);
        }

        #endregion

        #region 转换 数据库字段类型 为 c#类型

        public static string DbTypeToCS(string dbtype)
        {
            if (string.IsNullOrEmpty(dbtype))
            {
                return "string";
            }

            if (File.Exists(datatypefile))
            {
                string val = DatatypeMap.GetValueFromCfg(datatypefile, "DbToCS", dbtype.ToLower().Trim());
                if (!string.IsNullOrEmpty(val))
                {
                    return val;
                }
            }
            return dbtype.ToLower().Trim();
        }

        #endregion

        #region 是否c#中的值类型

        public static bool isValueType(string cstype)
        {
            if (string.IsNullOrEmpty(cstype) || !File.Exists(datatypefile))
            {
                return false;
            }

            string val = DatatypeMap.GetValueFromCfg(datatypefile, "ValueType", cstype.Trim());
            return (val == "true" || val == "是");
        }

        #endregion

        #region （存储过程参数）得到 数据库字段类型 的 长度 (包括是否需要加)

        public static string DbTypeLength(string dbtype, string datatype, string Length)
        {
            string lenVal = GetDbTypeLenVal(dbtype, datatype, Length);
            string procType = CSToProcType(dbtype, datatype);

            if (!string.IsNullOrEmpty(lenVal))
            {
                if (string.Equals(lenVal, "MAX", StringComparison.OrdinalIgnoreCase))
                {
                    lenVal = "-1";
                }
                return procType + "," + lenVal;
            }
            return procType;
        }

        private static string GetDbTypeLenVal(string dbType, string dataType, string length)
        {
            if (string.IsNullOrEmpty(dataType))
            {
                return string.Empty;
            }

            string typeTrim = dataType.Trim();
            string typeLower = typeTrim.ToLower();
            bool isSQLServer = dbType.StartsWith("SQL", StringComparison.OrdinalIgnoreCase);

            if (isSQLServer)
            {
                return GetSQLDataTypeLenVal(typeTrim, length);
            }

            switch (dbType)
            {
                case "Oracle":
                    return GetOracleLenVal(typeLower, length);
                case "MySQL":
                    return GetMySQLLenVal(typeLower, length);
                case "OleDb":
                    return GetOleDbLenVal(typeTrim, length);
                case "SQLite":
                    return GetSQLiteLenVal(typeTrim, length);
                default:
                    return length;
            }
        }

        public static string GetDataTypeLenVal(string datatype, string Length)
        {
            return GetSQLDataTypeLenVal(datatype, Length);
        }

        private static string GetSQLDataTypeLenVal(string datatype, string Length)
        {
            switch (datatype.Trim())
            {
                case "int":
                    return string.IsNullOrEmpty(Length) ? "4" : Length;
                case "char":
                    return string.IsNullOrWhiteSpace(Length) ? "10" : Length;
                case "nchar":
                    return string.IsNullOrWhiteSpace(Length) ? "10" : Length;
                case "varchar":
                case "nvarchar":
                case "varbinary":
                    if (Length.Length == 0 || Length == "0" || Length == "-1")
                    {
                        return "MAX";
                    }
                    return Length;
                case "bit":
                    return "1";
                case "float":
                case "numeric":
                case "decimal":
                case "money":
                case "smallmoney":
                case "binary":
                case "smallint":
                case "bigint":
                    return Length;
                case "image":
                case "datetime":
                case "smalldatetime":
                case "ntext":
                case "text":
                    return string.Empty;
                default:
                    return Length;
            }
        }

        private static string GetOracleLenVal(string typeLower, string length)
        {
            switch (typeLower)
            {
                case "number":
                    return string.IsNullOrEmpty(length) ? "4" : length;
                case "varchar2":
                case "char":
                    return string.IsNullOrEmpty(length) ? "50" : length;
                case "date":
                case "nchar":
                case "nvarchar2":
                case "long":
                case "long raw":
                case "bfile":
                case "blob":
                    return string.Empty;
                default:
                    return length;
            }
        }

        private static string GetMySQLLenVal(string typeLower, string length)
        {
            switch (typeLower)
            {
                case "number":
                    return string.IsNullOrEmpty(length) ? "4" : length;
                case "varchar2":
                case "char":
                    return string.IsNullOrEmpty(length) ? "50" : length;
                case "date":
                case "nchar":
                case "nvarchar2":
                case "long":
                case "long raw":
                case "bfile":
                case "blob":
                    return string.Empty;
                default:
                    return length;
            }
        }

        private static string GetOleDbLenVal(string datatype, string Length)
        {
            switch (datatype.Trim())
            {
                case "int":
                    return string.IsNullOrEmpty(Length) ? "4" : Length;
                case "varchar":
                case "char":
                    return string.IsNullOrEmpty(Length) ? "50" : Length;
                case "bit":
                    return "1";
                case "float":
                case "numeric":
                case "decimal":
                case "money":
                case "smallmoney":
                case "binary":
                case "smallint":
                case "bigint":
                    return Length;
                case "image":
                case "datetime":
                case "smalldatetime":
                case "nchar":
                case "nvarchar":
                case "ntext":
                case "text":
                    return string.Empty;
                default:
                    return Length;
            }
        }

        private static string GetSQLiteLenVal(string datatype, string Length)
        {
            switch (datatype.Trim())
            {
                case "int":
                case "integer":
                    return string.IsNullOrEmpty(Length) ? "4" : Length;
                case "varchar":
                case "char":
                    return string.IsNullOrEmpty(Length) ? "50" : Length;
                case "bit":
                    return "1";
                case "float":
                case "numeric":
                case "decimal":
                case "money":
                case "smallmoney":
                case "binary":
                case "smallint":
                case "bigint":
                case "blob":
                    return Length;
                case "image":
                case "datetime":
                case "smalldatetime":
                case "nchar":
                case "nvarchar":
                case "ntext":
                case "text":
                case "time":
                case "date":
                case "boolean":
                    return string.Empty;
                default:
                    return Length;
            }
        }

        #endregion

        #region 转换 【c#类型 和 数据类型】 转为 【存储过程的参数】

        public static string CSToProcType(string DbType, string cstype)
        {
            if (string.IsNullOrEmpty(cstype))
            {
                return cstype;
            }

            if (!File.Exists(datatypefile))
            {
                return cstype.ToLower().Trim();
            }

            string configSection;
            if (!_procTypeConfigMap.TryGetValue(DbType, out configSection))
            {
                return cstype;
            }

            string val = DatatypeMap.GetValueFromCfg(datatypefile, configSection, cstype.ToLower().Trim());
            return string.IsNullOrEmpty(val) ? cstype.ToLower().Trim() : val;
        }

        #endregion

        #region 该数据类型是否加单引号

        public static bool IsAddMark(string columnType)
        {
            if (string.IsNullOrEmpty(columnType) || !File.Exists(datatypefile))
            {
                return false;
            }

            string val = DatatypeMap.GetValueFromCfg(datatypefile, "AddMark", columnType.ToLower().Trim());
            return (val == "true" || val == "是");
        }

        #endregion

        #region byte型数据转16进制

        public static string ToHexString(byte[] bytes)
        {
            if (bytes == null || bytes.Length == 0)
            {
                return "0x";
            }

            char[] chars = new char[bytes.Length * 2];
            for (int i = 0; i < bytes.Length; i++)
            {
                int b = bytes[i];
                chars[i * 2] = hexDigits[b >> 4];
                chars[i * 2 + 1] = hexDigits[b & 0xF];
            }
            return "0x" + new string(chars);
        }

        #endregion

        #region  得到表的字段List对象信息

        public static List<ColumnInfo> GetColumnInfos(DataTable dt)
        {
            List<ColumnInfo> keys = new List<ColumnInfo>();
            if (dt == null)
            {
                return null;
            }

            HashSet<string> colExist = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (DataRow row in dt.Rows)
            {
                string columnName = row["ColumnName"].ToString();

                if (colExist.Contains(columnName))
                {
                    continue;
                }

                ColumnInfo key = new ColumnInfo();
                key.ColumnOrder = row["Colorder"].ToString();
                key.ColumnName = columnName;
                key.TypeName = row["TypeName"].ToString();
                key.IsIdentity = (row["IsIdentity"].ToString() == "√");
                key.IsPrimaryKey = (row["IsPK"].ToString() == "√");
                key.Length = row["Length"].ToString();
                key.Precision = row["Preci"].ToString();
                key.Scale = row["Scale"].ToString();
                key.Nullable = (row["cisNull"].ToString() == "√");
                key.DefaultVal = row["DefaultVal"].ToString();
                key.Description = row["DeText"].ToString();

                keys.Add(key);
                colExist.Add(columnName);
            }
            return keys;
        }

        public static DataTable GetColumnInfoDt(List<ColumnInfo> collist)
        {
            DataTable cTable = new DataTable();
            cTable.Columns.Add("colorder");
            cTable.Columns.Add("ColumnName");
            cTable.Columns.Add("TypeName");
            cTable.Columns.Add("Length");
            cTable.Columns.Add("Preci");
            cTable.Columns.Add("Scale");
            cTable.Columns.Add("IsIdentity");
            cTable.Columns.Add("isPK");
            cTable.Columns.Add("cisNull");
            cTable.Columns.Add("defaultVal");
            cTable.Columns.Add("deText");

            if (collist == null)
            {
                return cTable;
            }

            foreach (ColumnInfo col in collist)
            {
                DataRow newRow = cTable.NewRow();
                newRow["colorder"] = col.ColumnOrder;
                newRow["ColumnName"] = col.ColumnName;
                newRow["TypeName"] = col.TypeName;
                newRow["Length"] = col.Length;
                newRow["Preci"] = col.Precision;
                newRow["Scale"] = col.Scale;
                newRow["IsIdentity"] = (col.IsIdentity) ? "√" : "";
                newRow["isPK"] = (col.IsPrimaryKey) ? "√" : "";
                newRow["cisNull"] = (col.Nullable) ? "√" : "";
                newRow["defaultVal"] = col.DefaultVal;
                newRow["deText"] = col.Description;
                cTable.Rows.Add(newRow);
            }
            return cTable;
        }

        #endregion

        #region 得到标识列字段

        public static ColumnInfo GetIdentityKey(List<ColumnInfo> keys)
        {
            if (keys == null)
            {
                return null;
            }

            foreach (ColumnInfo field in keys)
            {
                if (field.IsIdentity)
                {
                    return field;
                }
            }
            return null;
        }

        public static bool HasNoIdentityKey(List<ColumnInfo> keys)
        {
            if (keys == null)
            {
                return false;
            }

            foreach (ColumnInfo field in keys)
            {
                if (field.IsPrimaryKey && !field.IsIdentity)
                {
                    return true;
                }
            }
            return false;
        }

        #endregion

        #region  根据列信息 得到参数的列表(基于Parameter方式)

        public static string DbParaHead(string DbType)
        {
            string result;
            if (_dbParaHeadMap.TryGetValue(DbType, out result))
            {
                return result;
            }
            return "Sql";
        }

        public static string DbParaDbType(string DbType)
        {
            string result;
            if (_dbParaDbTypeMap.TryGetValue(DbType, out result))
            {
                return result;
            }
            return "SqlDbType";
        }

        public static string preParameter(string DbType)
        {
            string prefix = "@";
            if (File.Exists(datatypefile))
            {
                string val = DatatypeMap.GetValueFromCfg(datatypefile, "ParamePrefix", DbType.ToUpper().Trim());
                if (!string.IsNullOrEmpty(val))
                {
                    prefix = val;
                }
            }
            return prefix;
        }

        public static bool IsHasIdentity(List<ColumnInfo> Keys)
        {
            if (Keys == null || Keys.Count == 0)
            {
                return false;
            }

            foreach (ColumnInfo key in Keys)
            {
                if (key.IsIdentity)
                {
                    return true;
                }
            }
            return false;
        }

        private static bool UseIdentityColumn(List<ColumnInfo> keys, bool identityIsPrior)
        {
            ColumnInfo field = GetIdentityKey(keys);
            bool hasPK = HasNoIdentityKey(keys);
            return (identityIsPrior && field != null) || (!hasPK && field != null);
        }

        public static string GetWhereParameterExpression(List<ColumnInfo> keys, bool IdentityisPrior, string DbType)
        {
            if (keys == null)
            {
                return string.Empty;
            }

            StringPlus strClass = new StringPlus();

            if (UseIdentityColumn(keys, IdentityisPrior))
            {
                ColumnInfo field = GetIdentityKey(keys);
                strClass.Append(field.ColumnName + "=" + preParameter(DbType) + field.ColumnName);
            }
            else
            {
                foreach (ColumnInfo key in keys)
                {
                    if (key.IsPrimaryKey || !key.IsIdentity)
                    {
                        strClass.Append(key.ColumnName + "=" + preParameter(DbType) + key.ColumnName + " and ");
                    }
                }
                strClass.DelLastChar("and");
            }
            return strClass.Value;
        }

        public static string GetPreParameter(List<ColumnInfo> keys, bool IdentityisPrior, string DbType)
        {
            if (keys == null)
            {
                return string.Empty;
            }

            StringPlus strclass = new StringPlus();
            StringPlus strclass2 = new StringPlus();
            string paraHead = DbParaHead(DbType);
            string paraDbType = DbParaDbType(DbType);
            string paraPrefix = preParameter(DbType);

            strclass.AppendSpaceLine(3, "" + paraHead + "Parameter[] parameters = {");

            if (UseIdentityColumn(keys, IdentityisPrior))
            {
                ColumnInfo field = GetIdentityKey(keys);
                strclass.AppendSpaceLine(5, "new " + paraHead + "Parameter(\"" + paraPrefix + "" + field.ColumnName + "\", " + paraDbType + "." + DbTypeLength(DbType, field.TypeName, "") + ")");
                strclass2.AppendSpaceLine(3, "parameters[0].Value = " + field.ColumnName + ";");
            }
            else
            {
                int n = 0;
                foreach (ColumnInfo key in keys)
                {
                    if (key.IsPrimaryKey || !key.IsIdentity)
                    {
                        strclass.AppendSpaceLine(5, "new " + paraHead + "Parameter(\"" + paraPrefix + "" + key.ColumnName + "\", " + paraDbType + "." + DbTypeLength(DbType, key.TypeName, key.Length) + "),");
                        strclass2.AppendSpaceLine(3, "parameters[" + n.ToString() + "].Value = " + key.ColumnName + ";");
                        n++;
                    }
                }
                strclass.DelLastComma();
            }
            strclass.AppendSpaceLine(3, "};");
            strclass.Append(strclass2.Value);
            return strclass.Value;
        }

        #endregion

        #region  根据列信息 得到参数的列表(基于SQL方式)

        public static string GetInParameter(List<ColumnInfo> keys, bool IdentityisPrior)
        {
            if (keys == null)
            {
                return string.Empty;
            }

            StringPlus strClass = new StringPlus();

            if (IdentityisPrior && GetIdentityKey(keys) != null)
            {
                ColumnInfo field = GetIdentityKey(keys);
                strClass.Append(DbTypeToCS(field.TypeName) + " " + field.ColumnName);
            }
            else
            {
                foreach (ColumnInfo key in keys)
                {
                    if (key.IsPrimaryKey || !key.IsIdentity)
                    {
                        strClass.Append(DbTypeToCS(key.TypeName) + " " + key.ColumnName + ",");
                    }
                }
                strClass.DelLastComma();
            }
            return strClass.Value;
        }

        public static string GetFieldstrlist(List<ColumnInfo> keys, bool IdentityisPrior)
        {
            if (keys == null)
            {
                return string.Empty;
            }

            StringPlus strFields = new StringPlus();

            if (IdentityisPrior && GetIdentityKey(keys) != null)
            {
                ColumnInfo field = GetIdentityKey(keys);
                strFields.Append(field.ColumnName);
            }
            else
            {
                foreach (ColumnInfo key in keys)
                {
                    if (key.IsPrimaryKey || !key.IsIdentity)
                    {
                        strFields.Append(key.ColumnName + ",");
                    }
                }
                strFields.DelLastComma();
            }

            return strFields.Value;
        }

        public static string GetFieldstrlistAdd(List<ColumnInfo> keys, bool IdentityisPrior)
        {
            if (keys == null)
            {
                return string.Empty;
            }

            StringPlus fields = new StringPlus();

            if (IdentityisPrior && GetIdentityKey(keys) != null)
            {
                ColumnInfo field = GetIdentityKey(keys);
                fields.Append(field.ColumnName);
            }
            else
            {
                foreach (ColumnInfo key in keys)
                {
                    if (key.IsPrimaryKey || !key.IsIdentity)
                    {
                        fields.Append(key.ColumnName + "+");
                    }
                }
                fields.DelLastChar("+");
            }
            return fields.Value;
        }

        public static string GetWhereExpression(List<ColumnInfo> keys, bool IdentityisPrior)
        {
            if (keys == null)
            {
                return string.Empty;
            }

            StringPlus strclass = new StringPlus();

            if (IdentityisPrior && GetIdentityKey(keys) != null)
            {
                ColumnInfo field = GetIdentityKey(keys);
                if (IsAddMark(field.TypeName))
                {
                    strclass.Append(field.ColumnName + "='\"+" + field.ColumnName + "+\"'");
                }
                else
                {
                    strclass.Append(field.ColumnName + "=\"+" + field.ColumnName + "+\"");
                }
            }
            else
            {
                foreach (ColumnInfo key in keys)
                {
                    if (key.IsPrimaryKey || !key.IsIdentity)
                    {
                        if (IsAddMark(key.TypeName))
                        {
                            strclass.Append(key.ColumnName + "='\"+" + key.ColumnName + "+\"' and ");
                        }
                        else
                        {
                            strclass.Append(key.ColumnName + "=\"+" + key.ColumnName + "+\" and ");
                        }
                    }
                }
                strclass.DelLastChar("and");
            }
            return strclass.Value;
        }

        public static string GetModelWhereExpression(List<ColumnInfo> keys, bool IdentityisPrior)
        {
            if (keys == null)
            {
                return string.Empty;
            }

            StringPlus strclass = new StringPlus();

            if (IdentityisPrior && GetIdentityKey(keys) != null)
            {
                ColumnInfo field = GetIdentityKey(keys);
                if (IsAddMark(field.TypeName))
                {
                    strclass.Append(field.ColumnName + "='\"+ model." + field.ColumnName + "+\"'");
                }
                else
                {
                    strclass.Append(field.ColumnName + "=\"+ model." + field.ColumnName + "+\"");
                }
            }
            else
            {
                foreach (ColumnInfo key in keys)
                {
                    if (key.IsPrimaryKey || !key.IsIdentity)
                    {
                        if (IsAddMark(key.TypeName))
                        {
                            strclass.Append(key.ColumnName + "='\"+ model." + key.ColumnName + "+\"' and ");
                        }
                        else
                        {
                            strclass.Append(key.ColumnName + "=\"+ model." + key.ColumnName + "+\" and ");
                        }
                    }
                }
                strclass.DelLastChar("and");
            }
            return strclass.Value;
        }

        #endregion

        #region  截取表的描述和字段描述信息

        public static string CutDescText(string descText, int cutLen, string ReplaceText)
        {
            if (string.IsNullOrWhiteSpace(descText))
            {
                return ReplaceText;
            }

            string trimmed = descText.Trim();
            int firstSep = trimmed.IndexOfAny(descSeparators);

            if (firstSep > 0)
            {
                return trimmed.Substring(0, firstSep);
            }

            if (trimmed.Length > cutLen)
            {
                return trimmed.Substring(0, cutLen);
            }

            return trimmed;
        }

        #endregion

        #region 字段排序

        public static int CompareByintOrder(ColumnInfo x, ColumnInfo y)
        {
            if (x == null)
            {
                return y == null ? 0 : -1;
            }
            if (y == null)
            {
                return 1;
            }

            int n, m;
            if (!int.TryParse(x.ColumnOrder, out n))
            {
                return -1;
            }
            if (!int.TryParse(y.ColumnOrder, out m))
            {
                return 1;
            }

            return n.CompareTo(m);
        }

        public static int CompareByOrder(ColumnInfo x, ColumnInfo y)
        {
            if (x == null)
            {
                return y == null ? 0 : -1;
            }
            if (y == null)
            {
                return 1;
            }

            return string.Compare(x.ColumnOrder, y.ColumnOrder, StringComparison.Ordinal);
        }

        #endregion

    }
}
