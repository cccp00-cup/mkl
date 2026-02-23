using DivinationSharp.Models;
using Microsoft.Extensions.Logging;

namespace DivinationSharp.Services;

/// <summary>
/// 星座服务实现
/// </summary>
public class ZodiacService : IZodiacService
{
    private readonly ILogger<ZodiacService> _logger;
    private readonly List<ZodiacSign> _zodiacSigns;
    private readonly Random _random;

    public ZodiacService(ILogger<ZodiacService> logger)
    {
        _logger = logger;
        _random = new Random();
        _zodiacSigns = InitializeZodiacSigns();
    }

    public ZodiacSign GetZodiacSign(DateTime date)
    {
        int month = date.Month;
        int day = date.Day;

        foreach (var sign in _zodiacSigns)
        {
            int startMonth = sign.StartDate.Month;
            int startDay = sign.StartDate.Day;
            int endMonth = sign.EndDate.Month;
            int endDay = sign.EndDate.Day;

            bool isInRange = false;

            if (startMonth == endMonth)
            {
                isInRange = month == startMonth && day >= startDay && day <= endDay;
            }
            else if (month == startMonth && day >= startDay)
            {
                isInRange = true;
            }
            else if (month == endMonth && day <= endDay)
            {
                isInRange = true;
            }
            else if (month > startMonth && month < endMonth)
            {
                isInRange = true;
            }
            else if (startMonth > endMonth) // 跨年星座（摩羯座）
            {
                if (month == startMonth && day >= startDay)
                    isInRange = true;
                else if (month == endMonth && day <= endDay)
                    isInRange = true;
                else if (month > startMonth || month < endMonth)
                    isInRange = true;
            }

            if (isInRange)
                return sign;
        }

        return _zodiacSigns[0]; // 默认返回白羊座
    }

    public string GetDailyFortune(ZodiacSign zodiacSign)
    {
        _logger.LogInformation("获取 {SignName} 今日运势", zodiacSign.Name);

        var fortunes = GetFortuneTemplates(zodiacSign.Name);
        var luckyNumbers = Enumerable.Range(1, 49).OrderBy(x => _random.Next()).Take(3).ToList();
        var luckyColors = GetLuckyColors();
        var luckyDirections = GetLuckyDirections();

        var fortune = fortunes[_random.Next(fortunes.Length)];

        var result = new System.Text.StringBuilder();
        result.AppendLine($"=== {zodiacSign.Name} 今日运势 ===");
        result.AppendLine();
        result.AppendLine($"综合运势：{GetStarRating(_random.Next(3, 6))}");
        result.AppendLine($"幸运数字：{string.Join(", ", luckyNumbers)}");
        result.AppendLine($"幸运颜色：{luckyColors[_random.Next(luckyColors.Length)]}");
        result.AppendLine($"幸运方位：{luckyDirections[_random.Next(luckyDirections.Length)]}");
        result.AppendLine();
        result.AppendLine("运势详解：");
        result.AppendLine(fortune);

        return result.ToString();
    }

    public string GetLoveFortune(ZodiacSign zodiacSign)
    {
        var loveFortunes = new[]
        {
            "今天你的魅力值爆棚，单身者有机会遇到心仪的对象，有伴侣者感情甜蜜。",
            "感情运势平稳，适合与伴侣进行深入交流，增进彼此了解。",
            "可能会遇到一些小摩擦，保持耐心和理解，问题会迎刃而解。",
            "今天适合独处思考，给自己一些空间，反而能让感情更清晰。",
            "桃花运旺盛，但要注意分辨真心与假意，不要被表象迷惑。",
            "与伴侣之间的默契度提升，适合一起规划未来。",
            "可能会收到意外的表白或惊喜，保持开放的心态。",
            "感情需要经营，今天适合为对方准备一个小惊喜。"
        };

        var result = new System.Text.StringBuilder();
        result.AppendLine($"=== {zodiacSign.Name} 爱情运势 ===");
        result.AppendLine();
        result.AppendLine($"爱情指数：{GetStarRating(_random.Next(2, 6))}");
        result.AppendLine();
        result.AppendLine(loveFortunes[_random.Next(loveFortunes.Length)]);
        result.AppendLine();
        result.AppendLine(GetLoveAdvice(zodiacSign.Name));

        return result.ToString();
    }

    public string GetCareerFortune(ZodiacSign zodiacSign)
    {
        var careerFortunes = new[]
        {
            "工作上会有新的机会出现，保持积极主动的态度，抓住时机。",
            "今天适合处理积压的工作，效率会比平时更高。",
            "可能会遇到一些挑战，但这也是展现能力的好机会。",
            "与同事的合作会非常顺利，团队项目有望取得进展。",
            "上司可能会注意到你的努力，保持专业的态度。",
            "适合学习新技能或参加培训，为未来做准备。",
            "工作中可能会有意外的收获，保持开放的心态。",
            "需要注意细节，避免因粗心而造成不必要的麻烦。"
        };

        var result = new System.Text.StringBuilder();
        result.AppendLine($"=== {zodiacSign.Name} 事业运势 ===");
        result.AppendLine();
        result.AppendLine($"事业指数：{GetStarRating(_random.Next(2, 6))}");
        result.AppendLine($"财运指数：{GetStarRating(_random.Next(2, 6))}");
        result.AppendLine();
        result.AppendLine(careerFortunes[_random.Next(careerFortunes.Length)]);
        result.AppendLine();
        result.AppendLine(GetCareerAdvice(zodiacSign.Element));

        return result.ToString();
    }

    public List<ZodiacSign> GetAllZodiacSigns()
    {
        return _zodiacSigns;
    }

    private List<ZodiacSign> InitializeZodiacSigns()
    {
        return new List<ZodiacSign>
        {
            new() {
                Name = "白羊座", StartDate = new DateTime(2000, 3, 21), EndDate = new DateTime(2000, 4, 19),
                Element = "火", RulingPlanet = "火星",
                Traits = "热情、冲动、勇敢、直率、有领导力"
            },
            new() {
                Name = "金牛座", StartDate = new DateTime(2000, 4, 20), EndDate = new DateTime(2000, 5, 20),
                Element = "土", RulingPlanet = "金星",
                Traits = "稳重、务实、耐心、忠诚、爱美"
            },
            new() {
                Name = "双子座", StartDate = new DateTime(2000, 5, 21), EndDate = new DateTime(2000, 6, 21),
                Element = "风", RulingPlanet = "水星",
                Traits = "机智、好奇、善变、善于沟通、多才多艺"
            },
            new() {
                Name = "巨蟹座", StartDate = new DateTime(2000, 6, 22), EndDate = new DateTime(2000, 7, 22),
                Element = "水", RulingPlanet = "月亮",
                Traits = "敏感、顾家、有同情心、直觉强、保护欲强"
            },
            new() {
                Name = "狮子座", StartDate = new DateTime(2000, 7, 23), EndDate = new DateTime(2000, 8, 22),
                Element = "火", RulingPlanet = "太阳",
                Traits = "自信、慷慨、有创造力、领导力强、爱面子"
            },
            new() {
                Name = "处女座", StartDate = new DateTime(2000, 8, 23), EndDate = new DateTime(2000, 9, 22),
                Element = "土", RulingPlanet = "水星",
                Traits = "完美主义、细心、务实、善于分析、乐于助人"
            },
            new() {
                Name = "天秤座", StartDate = new DateTime(2000, 9, 23), EndDate = new DateTime(2000, 10, 23),
                Element = "风", RulingPlanet = "金星",
                Traits = "优雅、公正、社交能力强、追求和谐、犹豫不决"
            },
            new() {
                Name = "天蝎座", StartDate = new DateTime(2000, 10, 24), EndDate = new DateTime(2000, 11, 22),
                Element = "水", RulingPlanet = "冥王星",
                Traits = "神秘、执着、直觉敏锐、有洞察力、占有欲强"
            },
            new() {
                Name = "射手座", StartDate = new DateTime(2000, 11, 23), EndDate = new DateTime(2000, 12, 21),
                Element = "火", RulingPlanet = "木星",
                Traits = "乐观、自由、爱冒险、诚实、哲学思维"
            },
            new() {
                Name = "摩羯座", StartDate = new DateTime(2000, 12, 22), EndDate = new DateTime(2000, 1, 19),
                Element = "土", RulingPlanet = "土星",
                Traits = "务实、有野心、自律、负责、传统"
            },
            new() {
                Name = "水瓶座", StartDate = new DateTime(2000, 1, 20), EndDate = new DateTime(2000, 2, 18),
                Element = "风", RulingPlanet = "天王星",
                Traits = "独立、创新、人道主义、友善、叛逆"
            },
            new() {
                Name = "双鱼座", StartDate = new DateTime(2000, 2, 19), EndDate = new DateTime(2000, 3, 20),
                Element = "水", RulingPlanet = "海王星",
                Traits = "浪漫、富有同情心、直觉强、艺术天赋、容易受影响"
            }
        };
    }

    private string[] GetFortuneTemplates(string signName)
    {
        return new[]
        {
            $"今天对{signName}来说是充满活力的一天，你的能量和热情会感染周围的人。适合开展新的计划和项目。",
            $"{signName}今天需要保持冷静和理性，可能会遇到一些小挫折，但只要坚持就能克服。",
            $"今天{signName}的直觉特别敏锐，相信你的第一感觉，它会指引你做出正确的决定。",
            $"{signName}今天适合与人合作，团队的力量会帮助你达成目标。不要独自承担所有责任。",
            $"今天{signName}可能会收到好消息，保持乐观的心态，好事正在向你走来。",
            $"{signName}今天需要关注自己的健康，适当休息，不要过度劳累。身体是革命的本钱。",
            $"今天{signName}的创造力爆棚，适合进行艺术创作或解决复杂问题。大胆表达你的想法。",
            $"{signName}今天可能会遇到一些挑战，但这也是成长的机会。勇敢面对，你会变得更强大。"
        };
    }

    private string[] GetLuckyColors()
    {
        return new[] { "红色", "蓝色", "绿色", "黄色", "紫色", "橙色", "粉色", "白色", "黑色", "金色" };
    }

    private string[] GetLuckyDirections()
    {
        return new[] { "东方", "南方", "西方", "北方", "东南", "东北", "西南", "西北" };
    }

    private string GetStarRating(int stars)
    {
        return new string('★', stars) + new string('☆', 5 - stars);
    }

    private string GetLoveAdvice(string signName)
    {
        return signName switch
        {
            "白羊座" => "爱情建议：学会放慢脚步，给对方更多时间和空间。",
            "金牛座" => "爱情建议：适当表达情感，不要让对方猜测你的想法。",
            "双子座" => "爱情建议：保持真诚，避免让对方感到不安。",
            "巨蟹座" => "爱情建议：建立安全感的同时，也要给对方独立空间。",
            "狮子座" => "爱情建议：学会倾听，爱情需要双方的付出。",
            "处女座" => "爱情建议：接受不完美，爱情不需要事事计较。",
            "天秤座" => "爱情建议：果断一些，优柔寡断可能错失良缘。",
            "天蝎座" => "爱情建议：学会信任，过度的控制欲会伤害感情。",
            "射手座" => "爱情建议：承诺也是一种浪漫，给对方安全感。",
            "摩羯座" => "爱情建议：工作再忙也要陪伴爱人，平衡事业与爱情。",
            "水瓶座" => "爱情建议：展现你的温柔一面，理性之外也需要感性。",
            "双鱼座" => "爱情建议：保持清醒，不要被幻想蒙蔽了双眼。",
            _ => "爱情建议：真诚待人，用心经营感情。"
        };
    }

    private string GetCareerAdvice(string element)
    {
        return element switch
        {
            "火" => "事业建议：发挥你的热情和行动力，但要注意控制脾气，与同事保持良好关系。",
            "土" => "事业建议：稳扎稳打是你的优势，适时展现灵活性会让你更上一层楼。",
            "风" => "事业建议：善用你的沟通能力，多与人交流会带来新的机会。",
            "水" => "事业建议：相信你的直觉，在关键时刻它会帮助你做出正确决策。",
            _ => "事业建议：保持专业态度，持续学习进步。"
        };
    }
}
