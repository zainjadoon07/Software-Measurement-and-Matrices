using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FASTsocieties_Project_SMM
{
    public static class Session
    {
        public static int UserID;
        public static string Role;
        public static string Name;
        public static int SocietyID;
        public static void Clear()
        {
            UserID = 0;
            Role = "";
            Name = "";
            SocietyID = 0;
        }
    }
}