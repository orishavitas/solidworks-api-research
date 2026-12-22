using System;
using System.Runtime.InteropServices;
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swpublished;

namespace SwClaudeReview
{
    [ComVisible(true)]
    [Guid("8d4025db-3f0a-4b6d-ae83-77d9527deae2")]
    [ProgId("SwClaudeReview.Addin")]
    [ClassInterface(ClassInterfaceType.None)]
    public class SwClaudeReviewAddin : ISwAddin
    {
        private ISldWorks _swApp;
        private SldWorks _swAppCoclass;
        private ICommandManager _cmdMgr;
        private ITaskpaneView _taskPane;
        private ReviewPanel _panel;
        private int _addinCookie;

        public bool ConnectToSW(object thisISW, int cookie)
        {
            _swApp = (ISldWorks)thisISW;
            _swAppCoclass = (SldWorks)thisISW;
            _addinCookie = cookie;
            _cmdMgr = (ICommandManager)_swApp.GetCommandManager(cookie);
            CreateTaskPane();
            return true;
        }

        public bool DisconnectFromSW()
        {
            if (_taskPane != null)
            {
                _taskPane.DeleteView();
                _taskPane = null;
            }

            _panel = null;
            _cmdMgr = null;
            _swApp = null;
            _swAppCoclass = null;
            _addinCookie = 0;
            return true;
        }

        private void CreateTaskPane()
        {
            // Known research-KB gap: this task-pane API is required by PLAN.md.
            // The installed SOLIDWORKS 29.5.1 interop exposes it on ISldWorks.
            _taskPane = (ITaskpaneView)_swApp.CreateTaskpaneView2("", "Claude Review");
            _panel = new ReviewPanel(_swApp);
            _taskPane.DisplayWindowFromHandle(_panel.Handle.ToInt32());
        }
    }
}
