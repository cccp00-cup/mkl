namespace DivinationSharp.Models;

/// <summary>
/// 塔罗牌领域解读
/// </summary>
public class TarotDomainReading
{
    /// <summary>
    /// 正位解读
    /// </summary>
    public string Upright { get; set; } = string.Empty;

    /// <summary>
    /// 逆位解读
    /// </summary>
    public string Reversed { get; set; } = string.Empty;
}

/// <summary>
/// 塔罗牌
/// </summary>
public class TarotCard
{
    /// <summary>
    /// 牌编号（0-21为大阿尔卡纳）
    /// </summary>
    public int Number { get; set; }

    /// <summary>
    /// 牌名
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// 关键词
    /// </summary>
    public string Keywords { get; set; } = string.Empty;

    /// <summary>
    /// 元素
    /// </summary>
    public string Element { get; set; } = string.Empty;

    /// <summary>
    /// 行星
    /// </summary>
    public string Planet { get; set; } = string.Empty;

    /// <summary>
    /// 希伯来字母
    /// </summary>
    public string HebrewLetter { get; set; } = string.Empty;

    /// <summary>
    /// 原型
    /// </summary>
    public string Archetype { get; set; } = string.Empty;

    /// <summary>
    /// 正位含义
    /// </summary>
    public string UprightMeaning { get; set; } = string.Empty;

    /// <summary>
    /// 逆位含义
    /// </summary>
    public string ReversedMeaning { get; set; } = string.Empty;

    /// <summary>
    /// 爱情解读
    /// </summary>
    public TarotDomainReading LoveReading { get; set; } = new();

    /// <summary>
    /// 事业解读
    /// </summary>
    public TarotDomainReading CareerReading { get; set; } = new();

    /// <summary>
    /// 财富解读
    /// </summary>
    public TarotDomainReading WealthReading { get; set; } = new();

    /// <summary>
    /// 健康解读
    /// </summary>
    public TarotDomainReading HealthReading { get; set; } = new();

    /// <summary>
    /// 建议
    /// </summary>
    public string Advice { get; set; } = string.Empty;

    /// <summary>
    /// 是否为正位
    /// </summary>
    public bool IsUpright { get; set; } = true;

    public string GetCurrentMeaning()
    {
        return IsUpright ? UprightMeaning : ReversedMeaning;
    }
}
