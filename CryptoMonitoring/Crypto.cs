using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CryptoMonitoring
{
    internal class Crypto
    {
        private string name { get; set; }
        private double count { get; set; }

        public Crypto(string name, double count)
        {
            this.name = name;
            this.count = count;
        }
        ~Crypto() { }
        public string GetName()
        {
            return name;
        }
        public double GetCount()
        {
            return count;
        }
        public void SetName(string name)
        {
            this.name = name;
        }
        public void SetCount(double count)
        {
            this.count = count;
        }
    }
}
