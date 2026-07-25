using System;
using System.Runtime.InteropServices;
using Microsoft.Win32;
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;
using SolidWorks.Interop.swpublished;

namespace SolidWorksModelInfo
{
    [ComVisible(true)]
    [Guid(AddinGuid)]
    [ProgId("CodeLesson.SolidWorksModelInfo")]
    public sealed class ModelInfoAddin : ISwAddin
    {
        private const string AddinGuid = "9B5BB247-65C1-43D8-8F98-2BA04118B895";
        private const int CommandGroupId = 7301;
        private const int ShowInfoCommandId = 1;

        private SldWorks application;
        private ICommandManager commandManager;
        private int addinCookie;

        public bool ConnectToSW(object thisSw, int cookie)
        {
            application = (SldWorks)thisSw;
            addinCookie = cookie;
            application.SetAddinCallbackInfo2(0, this, addinCookie);
            commandManager = application.GetCommandManager(addinCookie);
            CreateCommands();
            return true;
        }

        public bool DisconnectFromSW()
        {
            if (commandManager != null)
            {
                commandManager.RemoveCommandGroup(CommandGroupId);
            }

            commandManager = null;
            application = null;
            GC.Collect();
            GC.WaitForPendingFinalizers();
            return true;
        }

        public void ShowModelInfo()
        {
            var message = ModelInfoService.Describe(application?.IActiveDoc2);
            application?.SendMsgToUser2(
                message,
                (int)swMessageBoxIcon_e.swMbInformation,
                (int)swMessageBoxBtn_e.swMbOk);
        }

        public int CanShowModelInfo() => application?.IActiveDoc2 == null ? 0 : 1;

        private void CreateCommands()
        {
            const string title = "模型信息助手";
            var errors = 0;
            var group = commandManager.CreateCommandGroup2(
                CommandGroupId,
                title,
                "查看当前模型的基本信息",
                title,
                -1,
                true,
                ref errors);

            group.AddCommandItem2(
                "显示模型信息",
                -1,
                "显示名称、类型、配置和路径",
                "显示模型信息",
                0,
                nameof(ShowModelInfo),
                nameof(CanShowModelInfo),
                ShowInfoCommandId,
                (int)(swCommandItemType_e.swMenuItem | swCommandItemType_e.swToolbarItem));

            group.HasMenu = true;
            group.HasToolbar = true;
            group.Activate();
        }

        [ComRegisterFunction]
        public static void Register(Type type)
        {
            using (var addinKey = Registry.LocalMachine.CreateSubKey($@"SOFTWARE\SolidWorks\Addins\{{{AddinGuid}}}"))
            {
                addinKey?.SetValue(null, 0, RegistryValueKind.DWord);
                addinKey?.SetValue("Title", "模型信息助手");
                addinKey?.SetValue("Description", "显示当前 SOLIDWORKS 模型的基本信息");
            }

            using (var startupKey = Registry.CurrentUser.CreateSubKey($@"Software\SolidWorks\AddInsStartup\{{{AddinGuid}}}"))
            {
                startupKey?.SetValue(null, 1, RegistryValueKind.DWord);
            }
        }

        [ComUnregisterFunction]
        public static void Unregister(Type type)
        {
            Registry.LocalMachine.DeleteSubKeyTree($@"SOFTWARE\SolidWorks\Addins\{{{AddinGuid}}}", false);
            Registry.CurrentUser.DeleteSubKeyTree($@"Software\SolidWorks\AddInsStartup\{{{AddinGuid}}}", false);
        }
    }
}
