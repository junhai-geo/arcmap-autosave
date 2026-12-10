using System;
using ESRI.ArcGIS.Desktop.AddIns;
using ESRI.ArcGIS.Framework;

namespace AutoSave108.AddIn
{
    public class AutoSaveExtension : Extension
    {
        public AutoSaveExtension()
        {
        }

        protected override void OnStartup()
        {
            try
            {
                IApplication app = this.Hook as IApplication;
                AutoSaveManager.Instance.Initialize(app);
            }
            catch (Exception ex)
            {
                AutoSaveLogger.Log("Extension OnStartup 异常: " + ex.ToString());
            }
        }

        protected override void OnShutdown()
        {
            try
            {
                AutoSaveManager.Instance.Shutdown();
            }
            catch (Exception ex)
            {
                AutoSaveLogger.Log("Extension OnShutdown 异常: " + ex.ToString());
            }
        }
    }
}
