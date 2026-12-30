using HaspDemo.Core.Entities;

namespace HaspDemo.Core.Interfaces
{
    /// <summary>
    /// 检测原图保存契约。
    /// 业务层只通过这个接口存图，不再直接依赖 HALCON 检测器的具体类型，
    /// 以后换算法库时存图实现跟着换，业务层不用改。
    /// </summary>
    public interface IInspectionImageSaver
    {
        /// <summary>保存一帧检测原图，返回落盘后的完整路径。</summary>
        string Save(ImageData image, int productId);
    }
}
