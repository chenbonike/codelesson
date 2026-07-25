using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;

namespace SolidWorksModelInfo
{
    internal static class ModelInfoService
    {
        public static string Describe(ModelDoc2 model)
        {
            if (model == null)
            {
                return "当前没有打开的 SOLIDWORKS 文档。";
            }

            var configuration = model.ConfigurationManager?.ActiveConfiguration?.Name ?? "（无）";
            var path = string.IsNullOrWhiteSpace(model.GetPathName()) ? "（尚未保存）" : model.GetPathName();

            return $"名称：{model.GetTitle()}\n" +
                   $"类型：{GetDocumentType(model.GetType())}\n" +
                   $"配置：{configuration}\n" +
                   $"路径：{path}";
        }

        private static string GetDocumentType(int documentType)
        {
            switch ((swDocumentTypes_e)documentType)
            {
                case swDocumentTypes_e.swDocPART:
                    return "零件";
                case swDocumentTypes_e.swDocASSEMBLY:
                    return "装配体";
                case swDocumentTypes_e.swDocDRAWING:
                    return "工程图";
                default:
                    return "未知";
            }
        }
    }
}
