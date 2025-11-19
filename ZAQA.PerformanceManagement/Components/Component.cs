using System;
using System.Text;

namespace ZAQA.PerformanceManagement.Components
{
    public static class Component
    {
        public enum ModalTypes
        {
            Confirm,
            Delete
        }

        public static string CreatePassword(string pwd)
        {
            byte[] data = System.Text.Encoding.ASCII.GetBytes(pwd);
            data = new System.Security.Cryptography.SHA256Managed().ComputeHash(data);
            String hash = System.Text.Encoding.ASCII.GetString(data);

            return hash;
        }
    }
}
