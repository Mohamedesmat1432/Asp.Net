using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Services
{
    public class UserService
    {
        public int GetBirthYear(int age)
        {
            return DateTime.Now.Year - age;
        }
    }
}