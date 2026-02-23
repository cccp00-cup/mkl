namespace DivinationSharp.Models;

/// <summary>
/// 星座
/// </summary>
public class ZodiacSign
{
    /// <summary>
    /// 星座名称
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// 开始日期（月/日）
    /// </summary>
    public DateTime StartDate { get; set; }

    /// <summary>
    /// 结束日期（月/日）
    /// </summary>
    public DateTime EndDate { get; set; }

    /// <summary>
    /// 元素属性（火、土、风、水）
    /// </summary>
    public string Element { get; set; } = string.Empty;

    /// <summary>
    /// 守护星
    /// </summary>
    public string RulingPlanet { get; set; } = string.Empty;

    /// <summary>
    /// 性格特点
    /// </summary>
    public string Traits { get; set; } = string.Empty;
}
