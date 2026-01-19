using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace CGTSIM.Helper
{
    public static class MesExtensions
    {
        private static readonly Regex regex = new Regex(@"\s+");
        public static string TryGetElementValue(this XElement parentEl, string elementName, string defaultValue = "")
        {
            var foundEl = parentEl.Element(elementName);

            if (foundEl != null)
            {
                return foundEl.Value.Trim().Html2Text();//.EnleveAccent();
            }

            return defaultValue;
        }

    public static string Html2Text(this string tcString)
    {
        string newString;
        if (!String.IsNullOrEmpty(tcString))
        {
            //remplace les caracteres ASCII de la chaine

            string[,] laSpecial = new string[5, 2];
            //laSpecial[0][0] = "&amp;";
            //laSpecial[0][1] = "&";
            //laSpecial[1][0] = "&apos;";
            //laSpecial[1][1] = "'";
            //laSpecial[2][0] = "&quot;";
            //laSpecial[2][1] = "\"";
            //laSpecial[3][0] = "&lt;";
            //laSpecial[3][1] = "<";
            //laSpecial[4][0] = "&gt;";
            //laSpecial[4][1] = ">";
            laSpecial[0, 0] = "&amp;";
            laSpecial[0, 1] = "&";
            laSpecial[1, 0] = "&apos;";
            laSpecial[1, 1] = "'";
            laSpecial[2, 0] = "&quot;";
            laSpecial[2, 1] = "\"";
            laSpecial[3, 0] = "&lt;";
            laSpecial[3, 1] = "<";
            laSpecial[4, 0] = "&gt;";
            laSpecial[4, 1] = ">";
            for (int i = 0; i < 5; i++)
            {
                tcString = tcString.Replace(laSpecial[i, 0], laSpecial[i, 1]);
            }
        }
        return newString = (String.IsNullOrEmpty(tcString) ? "" : tcString);
    }
        public static DataTable ToDataTable<T>(this IList<T> data)
        {
            PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(typeof(T));
            DataTable dt = new DataTable();
            for (int i = 0; i < properties.Count; i++)
            {
                PropertyDescriptor property = properties[i];
                dt.Columns.Add(property.Name, property.PropertyType);
            }
            object[] values = new object[properties.Count];
            foreach (T item in data)
            {
                for (int i = 0; i < values.Length; i++)
                {
                    values[i] = properties[i].GetValue(item);
                }
                dt.Rows.Add(values);
            }
            return dt;
        }

        public static string RemoveExtraBlank(this String str)
        {
            return regex.Replace(str, " ");
        }
        public static bool IsDigitOnly(this String str)
        {

            foreach (char c in str.Trim())
            {
                if (c < '0' || c > '9')
                    return false;
            }

            return true;
        }
    }

}

