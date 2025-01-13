using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TestAplication
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // Ativa estilos visuais para os controles da aplicação.
            Application.EnableVisualStyles();
            // Define o comportamento de renderização de texto como padrão.
            Application.SetCompatibleTextRenderingDefault(false);
            // Inicia o formulário principal da aplicação.
            Application.Run(new Form1());
        }
    }
}
