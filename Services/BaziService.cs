using DivinationSharp.Models;
using Microsoft.Extensions.Logging;

namespace DivinationSharp.Services;

/// <summary>
/// 八字服务实现
/// </summary>
public class BaziService : IBaziService
{
    private readonly ILogger<BaziService> _logger;

    private static readonly string[] TianGan = { "甲", "乙", "丙", "丁", "戊", "己", "庚", "辛", "壬", "癸" };
    private static readonly string[] DiZhi = { "子", "丑", "寅", "卯", "辰", "巳", "午", "未", "申", "酉", "戌", "亥" };
    private static readonly string[] ZodiacAnimals = { "鼠", "牛", "虎", "兔", "龙", "蛇", "马", "羊", "猴", "鸡", "狗", "猪" };
    private static readonly string[] FiveElementsMap = { "木", "木", "火", "火", "土", "土", "金", "金", "水", "水" };

    public BaziService(ILogger<BaziService> logger)
    {
        _logger = logger;
    }

    public BaziInfo CalculateBazi(DateTime birthDate)
    {
        _logger.LogInformation("计算八字: {BirthDate}", birthDate);

        var bazi = new BaziInfo();

        // 计算年柱
        int yearOffset = (birthDate.Year - 4) % 60;
        int yearGanIndex = yearOffset % 10;
        int yearZhiIndex = yearOffset % 12;
        bazi.YearGan = TianGan[yearGanIndex];
        bazi.YearZhi = DiZhi[yearZhiIndex];
        bazi.Zodiac = ZodiacAnimals[yearZhiIndex];

        // 计算月柱（简化算法）
        int month = birthDate.Month;
        int monthGanIndex = (yearGanIndex % 5) * 2 + ((month + 1) % 12);
        if (monthGanIndex >= 10) monthGanIndex -= 10;
        int monthZhiIndex = (month + 1) % 12;
        bazi.MonthGan = TianGan[monthGanIndex];
        bazi.MonthZhi = DiZhi[monthZhiIndex];

        // 计算日柱（简化算法）
        int daysSince1900 = (int)(birthDate - new DateTime(1900, 1, 1)).TotalDays;
        int dayOffset = (daysSince1900 + 10) % 60;
        int dayGanIndex = dayOffset % 10;
        int dayZhiIndex = dayOffset % 12;
        bazi.DayGan = TianGan[dayGanIndex];
        bazi.DayZhi = DiZhi[dayZhiIndex];

        // 计算时柱
        int hour = birthDate.Hour;
        int hourZhiIndex = ((hour + 1) / 2) % 12;
        int hourGanIndex = (dayGanIndex % 5) * 2 + hourZhiIndex;
        if (hourGanIndex >= 10) hourGanIndex -= 10;
        bazi.HourGan = TianGan[hourGanIndex];
        bazi.HourZhi = DiZhi[hourZhiIndex];

        // 计算五行
        bazi.FiveElements = CalculateFiveElements(bazi);

        return bazi;
    }

    public string GetFiveElementsAnalysis(BaziInfo bazi)
    {
        var elements = new Dictionary<string, int>
        {
            ["金"] = 0,
            ["木"] = 0,
            ["水"] = 0,
            ["火"] = 0,
            ["土"] = 0
        };

        // 统计天干五行
        CountElement(elements, bazi.YearGan);
        CountElement(elements, bazi.MonthGan);
        CountElement(elements, bazi.DayGan);
        CountElement(elements, bazi.HourGan);

        // 地支五行映射
        CountDiZhiElement(elements, bazi.YearZhi);
        CountDiZhiElement(elements, bazi.MonthZhi);
        CountDiZhiElement(elements, bazi.DayZhi);
        CountDiZhiElement(elements, bazi.HourZhi);

        var analysis = new System.Text.StringBuilder();
        analysis.AppendLine("五行分析：");
        analysis.AppendLine($"  金：{elements["金"]}  木：{elements["木"]}  水：{elements["水"]}  火：{elements["火"]}  土：{elements["土"]}");

        // 分析五行强弱
        var maxElement = elements.OrderByDescending(x => x.Value).First();
        var minElement = elements.OrderBy(x => x.Value).First();

        analysis.AppendLine($"\n最强五行：{maxElement.Key}（{GetElementTrait(maxElement.Key)}）");
        analysis.AppendLine($"最弱五行：{minElement.Key}（建议加强{GetElementTrait(minElement.Key)}方面的修养）");

        return analysis.ToString();
    }

    public string GetFortuneReading(BaziInfo bazi)
    {
        var reading = new System.Text.StringBuilder();
        reading.AppendLine("八字命盘解读：");
        reading.AppendLine($"生肖：{bazi.Zodiac}");
        reading.AppendLine($"日主：{bazi.DayGan}（{GetGanTrait(bazi.DayGan)}）");
        reading.AppendLine();
        reading.AppendLine(GetFiveElementsAnalysis(bazi));
        reading.AppendLine();
        reading.AppendLine("性格特点：");
        reading.AppendLine(GetPersonalityAnalysis(bazi));
        reading.AppendLine();
        reading.AppendLine("运势建议：");
        reading.AppendLine(GetFortuneAdvice(bazi));

        return reading.ToString();
    }

    private string CalculateFiveElements(BaziInfo bazi)
    {
        var elements = new HashSet<string>();
        elements.Add(GetGanElement(bazi.YearGan));
        elements.Add(GetGanElement(bazi.MonthGan));
        elements.Add(GetGanElement(bazi.DayGan));
        elements.Add(GetGanElement(bazi.HourGan));
        return string.Join("、", elements);
    }

    private string GetGanElement(string gan)
    {
        int index = Array.IndexOf(TianGan, gan);
        return index >= 0 ? FiveElementsMap[index] : "未知";
    }

    private void CountElement(Dictionary<string, int> elements, string gan)
    {
        string element = GetGanElement(gan);
        if (elements.ContainsKey(element))
            elements[element]++;
    }

    private void CountDiZhiElement(Dictionary<string, int> elements, string zhi)
    {
        var zhiElements = new Dictionary<string, string>
        {
            ["子"] = "水", ["丑"] = "土", ["寅"] = "木", ["卯"] = "木",
            ["辰"] = "土", ["巳"] = "火", ["午"] = "火", ["未"] = "土",
            ["申"] = "金", ["酉"] = "金", ["戌"] = "土", ["亥"] = "水"
        };

        if (zhiElements.TryGetValue(zhi, out var element) && elements.ContainsKey(element))
            elements[element]++;
    }

    private string GetElementTrait(string element)
    {
        return element switch
        {
            "金" => "刚毅果断，重义气",
            "木" => "仁慈正直，有上进心",
            "水" => "聪明机智，善变通",
            "火" => "热情积极，有领导力",
            "土" => "稳重踏实，讲信用",
            _ => "平衡"
        };
    }

    private string GetGanTrait(string gan)
    {
        return gan switch
        {
            "甲" => "阳木 - 参天大树，正直向上",
            "乙" => "阴木 - 花草藤蔓，柔韧温和",
            "丙" => "阳火 - 太阳之火，热情光明",
            "丁" => "阴火 - 灯烛之火，文雅细腻",
            "戊" => "阳土 - 城墙之土，厚重稳重",
            "己" => "阴土 - 田园之土，包容滋养",
            "庚" => "阳金 - 刀剑之金，刚毅果断",
            "辛" => "阴金 - 珠玉之金，精致内敛",
            "壬" => "阳水 - 江河之水，奔放智慧",
            "癸" => "阴水 - 雨露之水，细腻柔和",
            _ => "未知"
        };
    }

    private string GetPersonalityAnalysis(BaziInfo bazi)
    {
        var traits = new List<string>();

        // 根据日主分析性格
        traits.Add(GetGanTrait(bazi.DayGan));

        // 根据生肖补充
        traits.Add(GetZodiacTrait(bazi.Zodiac));

        return string.Join("\n", traits);
    }

    private string GetZodiacTrait(string zodiac)
    {
        return zodiac switch
        {
            "鼠" => "机智灵活，善于理财",
            "牛" => "勤奋踏实，任劳任怨",
            "虎" => "勇敢果断，有领导才能",
            "兔" => "温和善良，心思细腻",
            "龙" => "自信豪迈，富有创造力",
            "蛇" => "智慧深沉，善于谋划",
            "马" => "热情奔放，追求自由",
            "羊" => "温柔体贴，富有同情心",
            "猴" => "聪明伶俐，善于交际",
            "鸡" => "勤奋守时，注重细节",
            "狗" => "忠诚可靠，正义感强",
            "猪" => "诚实善良，乐于助人",
            _ => ""
        };
    }

    private string GetFortuneAdvice(BaziInfo bazi)
    {
        var advice = new System.Text.StringBuilder();

        advice.AppendLine("1. 事业发展：发挥" + GetGanTrait(bazi.DayGan).Split(' ')[2] + "的优势，在适合的领域深耕。");
        advice.AppendLine("2. 人际关系：以真诚待人，善用" + bazi.Zodiac + "的特质建立良好人脉。");
        advice.AppendLine("3. 健康养生：注意" + GetHealthAdvice(bazi) + "方面的保养。");
        advice.AppendLine("4. 财运建议：稳扎稳打，不宜冒进，量入为出。");

        return advice.ToString();
    }

    private string GetHealthAdvice(BaziInfo bazi)
    {
        return bazi.DayGan switch
        {
            "甲" or "乙" => "肝胆和眼睛",
            "丙" or "丁" => "心脏和血液循环",
            "戊" or "己" => "脾胃和消化系统",
            "庚" or "辛" => "肺呼吸系统",
            "壬" or "癸" => "肾和泌尿系统",
            _ => "整体"
        };
    }
}
