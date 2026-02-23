namespace DivinationSharp.Models;

/// <summary>
/// 易经六十四卦
/// </summary>
public class IChingHexagram
{
    /// <summary>
    /// 卦序号（1-64）
    /// </summary>
    public int Number { get; set; }

    /// <summary>
    /// 卦名
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// 卦象符号
    /// </summary>
    public string Symbol { get; set; } = string.Empty;

    /// <summary>
    /// 卦辞
    /// </summary>
    public string Text { get; set; } = string.Empty;

    /// <summary>
    /// 卦象解释
    /// </summary>
    public string Meaning { get; set; } = string.Empty;

    /// <summary>
    /// 运势解读
    /// </summary>
    public string Fortune { get; set; } = string.Empty;

    /// <summary>
    /// 上卦
    /// </summary>
    public string UpperTrigram { get; set; } = string.Empty;

    /// <summary>
    /// 下卦
    /// </summary>
    public string LowerTrigram { get; set; } = string.Empty;
}
