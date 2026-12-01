using System;
using System.Collections.Generic;
using System.Text;
using Zxcvbn;
namespace Services
{
    public interface IPasswordService
    { 
        int GetStrength(string password);
    }

    //This file also declares PasswordService: the assignment asks each file to be named after the type it declares, so move it to PasswordService.cs
    public class PasswordService : IPasswordService
        {
            public int GetStrength(string password)
            {
                if (password == null)
                    return -1;
                return Zxcvbn.Core.EvaluatePassword(password).Score;
            }
        }
    }
 
 
