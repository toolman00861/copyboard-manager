using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using CopyboardManager.Models;

namespace CopyboardManager.Services
{
    /// <summary>
    /// JSON持久化服务，负责剪贴板历史记录的保存和加载
    /// </summary>
    public class JsonPersistenceService
    {
        private readonly string _dataFilePath;
        private readonly JsonSerializerOptions _jsonOptions;

        /// <summary>
        /// 初始化JSON持久化服务
        /// </summary>
        public JsonPersistenceService()
        {
            // 获取应用程序数据目录
            var appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            var appFolder = Path.Combine(appDataPath, "CopyboardManager");
            
            // 确保目录存在
            Directory.CreateDirectory(appFolder);
            
            _dataFilePath = Path.Combine(appFolder, "clipboard_history.json");
            
            // 配置JSON序列化选项
            _jsonOptions = new JsonSerializerOptions
            {
                WriteIndented = true,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                Converters = { new JsonStringEnumConverter() }
            };
        }

        /// <summary>
        /// 保存剪贴板历史记录到JSON文件
        /// </summary>
        /// <param name="clipboardItems">要保存的剪贴板项目列表</param>
        /// <returns>保存操作的任务</returns>
        public async Task SaveClipboardHistoryAsync(IEnumerable<ClipboardItem> clipboardItems)
        {
            try
            {
                var json = JsonSerializer.Serialize(clipboardItems, _jsonOptions);
                await File.WriteAllTextAsync(_dataFilePath, json);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"保存剪贴板历史记录失败: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// 从JSON文件加载剪贴板历史记录
        /// </summary>
        /// <returns>加载的剪贴板项目列表</returns>
        public async Task<List<ClipboardItem>> LoadClipboardHistoryAsync()
        {
            try
            {
                if (!File.Exists(_dataFilePath))
                {
                    return new List<ClipboardItem>();
                }

                var json = await File.ReadAllTextAsync(_dataFilePath);
                
                if (string.IsNullOrWhiteSpace(json))
                {
                    return new List<ClipboardItem>();
                }

                var items = JsonSerializer.Deserialize<List<ClipboardItem>>(json, _jsonOptions);
                return items ?? new List<ClipboardItem>();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"加载剪贴板历史记录失败: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// 清空保存的剪贴板历史记录
        /// </summary>
        /// <returns>清空操作的任务</returns>
        public async Task ClearSavedHistoryAsync()
        {
            try
            {
                if (File.Exists(_dataFilePath))
                {
                    await File.WriteAllTextAsync(_dataFilePath, "[]");
                }
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"清空剪贴板历史记录失败: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// 检查是否存在保存的历史记录文件
        /// </summary>
        /// <returns>如果存在历史记录文件则返回true</returns>
        public bool HasSavedHistory()
        {
            return File.Exists(_dataFilePath) && new FileInfo(_dataFilePath).Length > 0;
        }

        /// <summary>
        /// 获取保存文件的路径
        /// </summary>
        /// <returns>保存文件的完整路径</returns>
        public string GetSaveFilePath()
        {
            return _dataFilePath;
        }

        /// <summary>
        /// 获取保存文件的大小（字节）
        /// </summary>
        /// <returns>文件大小，如果文件不存在则返回0</returns>
        public long GetSaveFileSize()
        {
            if (File.Exists(_dataFilePath))
            {
                return new FileInfo(_dataFilePath).Length;
            }
            return 0;
        }
    }
}