using System;

namespace CopyboardManager.Models
{
    /// <summary>
    /// 表示剪贴板中的一个项目
    /// </summary>
    public class ClipboardItem
    {
        /// <summary>
        /// 唯一标识符
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// 剪贴板内容
        /// </summary>
        public string Content { get; set; }

        /// <summary>
        /// 内容类型
        /// </summary>
        public ClipboardContentType ContentType { get; set; }

        /// <summary>
        /// 复制时间
        /// </summary>
        public DateTime CopiedTime { get; set; }

        /// <summary>
        /// 创建一个新的剪贴板项目
        /// </summary>
        public ClipboardItem()
        {
            Id = Guid.NewGuid();
            CopiedTime = DateTime.Now;
        }

        /// <summary>
        /// 创建一个新的剪贴板项目
        /// </summary>
        /// <param name="content">剪贴板内容</param>
        /// <param name="contentType">内容类型</param>
        public ClipboardItem(string content, ClipboardContentType contentType)
        {
            Id = Guid.NewGuid();
            Content = content;
            ContentType = contentType;
            CopiedTime = DateTime.Now;
        }
    }

    /// <summary>
    /// 剪贴板内容类型
    /// </summary>
    public enum ClipboardContentType
    {
        /// <summary>
        /// 文本内容
        /// </summary>
        Text,

        /// <summary>
        /// 图片内容
        /// </summary>
        Image,

        /// <summary>
        /// 文件内容
        /// </summary>
        File,

        /// <summary>
        /// 其他内容
        /// </summary>
        Other
    }
}