using System;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Kbg.NppPluginNET.PluginInfrastructure;
using NppUUIDPlugin.Forms;

namespace Kbg.NppPluginNET
{
    class Main
    {
        internal const string PluginName = "UUID Clipboard Monitor";

        static int idShowPanel = 0;

        static UuidPanelForm panelForm = null;
        static bool panelVisible = false;

        internal static void CommandMenuInit()
        {
            PluginBase.SetCommand(0, "Show/Hide Panel", TogglePanel,
                new ShortcutKey(true, false, true, Keys.U));
            PluginBase.SetCommand(1, "Pause/Resume Monitoring", TogglePauseResume);
            PluginBase.SetCommand(2, "---", null);
            PluginBase.SetCommand(3, "About", ShowAbout);
        }

        internal static void SetToolBarIcons()
        {
        }

        internal static void OnNotification(ScNotification notification)
        {
            if (notification.Header.Code == (uint)NppMsg.NPPN_READY)
            {
                // TODO: load settings, register clipboard listener, auto-show panel
            }
        }

        internal static void PluginCleanUp()
        {
            // TODO: save settings, unregister clipboard listener
        }

        static void TogglePanel()
        {
            if (panelForm == null)
            {
                panelForm = new UuidPanelForm();

                using (Bitmap newBmp = new Bitmap(16, 16))
                using (Graphics g = Graphics.FromImage(newBmp))
                {
                    g.Clear(Color.Transparent);
                    g.DrawString("U", new Font("Consolas", 10, FontStyle.Bold), Brushes.DodgerBlue, -2, 0);

                    NppTbData tbData = new NppTbData
                    {
                        hClient = panelForm.Handle,
                        pszName = PluginName,
                        dlgID = idShowPanel,
                        uMask = NppTbMsg.DWS_DF_CONT_RIGHT | NppTbMsg.DWS_ICONTAB,
                        hIconTab = (uint)newBmp.GetHicon(),
                        pszModuleName = PluginName
                    };

                    IntPtr ptrNppTbData = Marshal.AllocHGlobal(Marshal.SizeOf(tbData));
                    Marshal.StructureToPtr(tbData, ptrNppTbData, false);

                    Win32.SendMessage(
                        PluginBase.nppData._nppHandle,
                        (uint)NppMsg.NPPM_DMMREGASDCKDLG,
                        0,
                        ptrNppTbData);

                    Marshal.FreeHGlobal(ptrNppTbData);
                }

                panelVisible = true;
            }
            else
            {
                if (panelVisible)
                {
                    Win32.SendMessage(PluginBase.nppData._nppHandle,
                        (uint)NppMsg.NPPM_DMMHIDE, 0, panelForm.Handle);
                    panelVisible = false;
                }
                else
                {
                    Win32.SendMessage(PluginBase.nppData._nppHandle,
                        (uint)NppMsg.NPPM_DMMSHOW, 0, panelForm.Handle);
                    panelVisible = true;
                }
            }
        }

        static void TogglePauseResume()
        {
            // TODO: toggle clipboard monitoring
        }

        static void ShowAbout()
        {
            MessageBox.Show(
                "UUID Clipboard Monitor v1.0\n\n" +
                "Monitors the clipboard for UUID strings and displays them\n" +
                "in a dockable panel with string and byte representations.",
                "About UUID Clipboard Monitor",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
    }
}
