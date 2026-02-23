namespace DivinationSharp.Models;

/// <summary>
/// 八字信息
/// </summary>
public class BaziInfo
{
    /// <summary>
    /// 年柱天干
    /// </summary>
    public string YearGan { get; set; } = string.Empty;

    /// <summary>
    /// 年柱地支
    /// </summary>
    public string YearZhi { get; set; } = string.Empty;

    /// <summary>
    /// 月柱天干
    /// </summary>
    public string MonthGan { get; set; } = string.Empty;

    /// <summary>
    /// 月柱地支
    /// </summary>
    public string MonthZhi { get; set; } = string.Empty;

    /// <summary>
    /// 日柱天干
    /// </summary>
    public string DayGan { get; set; } = string.Empty;

    /// <summary>
    /// 日柱地支
    /// </summary>
    public string DayZhi { get; set; } = string.Empty;

    /// <summary>
    /// 时柱天干
    /// </summary>
    public string HourGan { get; set; } = string.Empty;

    /// <summary>
    /// 时柱地支
    /// </summary>
    public string HourZhi { get; set; } = string.Empty;

    /// <summary>
    /// 生肖
    /// </summary>
    public string Zodiac { get; set; } = string.Empty;

    /// <summary>
    /// 五行属性
    /// </summary>
    public string FiveElements { get; set; } = string.Empty;

    public override string ToString()
    {
        return $"年柱：{YearGan}{YearZhi} 月柱：{MonthGan}{MonthZhi} 日柱：{DayGan}{DayZhi} 时柱：{HourGan}{HourZhi}";
    }
}
