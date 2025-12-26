using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AGENDAMENTOS.BACKEND.APPLICATION.Services.Security
{
    public interface IDataEncryptionService
    {
        string Decrypt(string encryptedText);
        string Encrypt(string plainText);
    }
}