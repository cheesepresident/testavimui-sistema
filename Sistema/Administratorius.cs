using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistema
{
    public class Administratorius
    {
        public int AdministratoriusID { get; set; }
        public string Vardas { get; set; }
        public string Pavarde { get; set; }
        public string elektroninisPastas { get; set; }
        public int prisijungimoID { get; set; }

        internal void Show()
        {
            throw new NotImplementedException();
        }
    }
}


