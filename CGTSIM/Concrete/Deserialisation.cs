using CGTSIM.Abstraite;
using CGTSIM.Entite;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CGTSIM.Concrete
{
    public class Deserialisation<Object>:IDeserialisation<Object>
    {
        public List<T> Deserializer<T>(string strReadFile)
        {
            var type = typeof(T);
            List<String> ftListLines = null;
            string extension = Path.GetExtension(strReadFile);
            //List<Controle99> ftListObject = new List<Controle99>();
            if (String.Compare(extension, ".010") == 0)
            {
                type = typeof(Unite);
                var ftListObject = new List<Unite>();

                //string strReadFile_ftAdresse = pathGroupe + "\\" + "CEFO0120.70";
                // string strReadFile_ftAdresse = strReadFile;
                try
                {
                    ftListLines = File.ReadLines(strReadFile).Where(line => line != "").ToList();
                }
                catch (FileNotFoundException )
                {
                    throw;
                }

                foreach (var line in ftListLines)
                {
                    Unite obj = new Unite();
                    obj.Filler_1 = line.Substring(0, 4);
                    obj.No_ID = line.Substring(4, 8);
                    obj.Filler_2 = line.Substring(12, 23);
                    obj.No_Foncier = line.Substring(35, 8);
                    obj.Nom_Voie = line.Substring(43, 35);
                    obj.Filler_3 = line.Substring(78, 31);
                    obj.Civique_1 = line.Substring(109, 7);
                    obj.Civique_2 = line.Substring(116, 7);
                    obj.Code_voie = line.Substring(123, 4);
                    obj.Lien_Voie = line.Substring(127, 5);
                    obj.Orient = line.Substring(132, 1);
                    obj.Filler_4 = line.Substring(133, 124);
                    obj.No_Corpo = line.Substring(257, 2);

                    //obj.N_Autorise = line.Substring(70, 3);

                    ftListObject.Add(obj);
                }
                return ftListObject.Select(v => v != null ? (T)Convert.ChangeType(v, type) : default(T)).ToList();
            }
            else // exp .10
                if (String.Compare(extension, ".030") == 0)
                {
                    type = typeof(Valeur);
                    var ftListObject = new List<Valeur>();

                    //string strReadFile_ftAdresse = pathGroupe + "\\" + "CEFO0120.70";
                    // string strReadFile_ftAdresse = strReadFile;
                    try
                    {
                        ftListLines = File.ReadLines(strReadFile).Where(line => line != "").ToList();
                    }
                    catch (FileNotFoundException )
                    {
                        throw;
                    }

                    foreach (var line in ftListLines)
                    {
                        Valeur obj = new Valeur();
                        obj.Filler_1 = line.Substring(0, 4);
                        obj.No_Id = line.Substring(4, 8);
                        obj.Filler_2 = line.Substring(12, 5);
                        obj.Val_Ter = line.Substring(17, 10);
                        obj.Val_Bat = line.Substring(27, 10);
                        obj.Filler_3 = line.Substring(37, 43);
                        obj.No_Foncier = line.Substring(80, 8);
                        obj.No_Corpo = line.Substring(88, 2);
                        obj.Filler_4 = line.Substring(90, 30);
                        obj.ValeurTot = line.Substring(120, 10);

                        ftListObject.Add(obj);
                    }
                    return ftListObject.Select(v => v != null ? (T)Convert.ChangeType(v, type) : default(T)).ToList();
                }
                else return null;
                
        }
    }
}
