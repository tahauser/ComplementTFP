using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CGTSIM.Abstraite
{
    public interface IDeserialisation<Object>
    {
        List<T> Deserializer<T>(string strReadFile);
    }
}
