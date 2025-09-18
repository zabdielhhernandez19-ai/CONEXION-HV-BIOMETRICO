using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows.Forms;


class HikVisionSdk
{
    // Decaslramos la funciones a usar concidiendo con la firma del SDK
    [DllImport("HCNetSDK.dll")]
    public static extern bool NET_DVR_Init();

    [DllImport("HCNetSDK.dll")]
    public static extern bool NET_DVR_Cleanup();
}

namespace CONEXION_HV_BIOMETRICO
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            bool ok=HikVisionSdk.NET_DVR_Init();
            Console.WriteLine("SDK Init: " + ok);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());

            HikVisionSdk.NET_DVR_Cleanup();

        }
    }
}
