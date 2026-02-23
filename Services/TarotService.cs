using DivinationSharp.Models;
using Microsoft.Extensions.Logging;

namespace DivinationSharp.Services;

/// <summary>
/// 塔罗牌服务实现
/// </summary>
public class TarotService : ITarotService
{
    private readonly ILogger<TarotService> _logger;
    private readonly List<TarotCard> _cards;
    private readonly Random _random;

    public TarotService(ILogger<TarotService> logger)
    {
        _logger = logger;
        _random = new Random();
        _cards = InitializeCards();
    }

    public TarotCard DrawCard()
    {
        var card = _cards[_random.Next(_cards.Count)];
        var drawnCard = new TarotCard
        {
            Number = card.Number,
            Name = card.Name,
            Keywords = card.Keywords,
            Element = card.Element,
            Planet = card.Planet,
            HebrewLetter = card.HebrewLetter,
            Archetype = card.Archetype,
            UprightMeaning = card.UprightMeaning,
            ReversedMeaning = card.ReversedMeaning,
            LoveReading = card.LoveReading,
            CareerReading = card.CareerReading,
            WealthReading = card.WealthReading,
            HealthReading = card.HealthReading,
            Advice = card.Advice,
            IsUpright = _random.Next(2) == 0
        };

        _logger.LogInformation("抽取塔罗牌: {CardName}, 正位: {IsUpright}", drawnCard.Name, drawnCard.IsUpright);
        return drawnCard;
    }

    public TarotCard[] DrawCards(int count)
    {
        if (count < 1 || count > _cards.Count)
            throw new ArgumentException($"牌数必须在 1 到 {_cards.Count} 之间");

        var drawnCards = new List<TarotCard>();
        var availableCards = new List<TarotCard>(_cards);

        for (int i = 0; i < count; i++)
        {
            int index = _random.Next(availableCards.Count);
            var card = availableCards[index];
            availableCards.RemoveAt(index);

            drawnCards.Add(new TarotCard
            {
                Number = card.Number,
                Name = card.Name,
                Keywords = card.Keywords,
                Element = card.Element,
                Planet = card.Planet,
                HebrewLetter = card.HebrewLetter,
                Archetype = card.Archetype,
                UprightMeaning = card.UprightMeaning,
                ReversedMeaning = card.ReversedMeaning,
                LoveReading = card.LoveReading,
                CareerReading = card.CareerReading,
                WealthReading = card.WealthReading,
                HealthReading = card.HealthReading,
                Advice = card.Advice,
                IsUpright = _random.Next(2) == 0
            });
        }

        _logger.LogInformation("抽取 {Count} 张塔罗牌", count);
        return drawnCards.ToArray();
    }

    public string GetSpreadReading(TarotCard[] cards, string spreadType = "通用")
    {
        if (cards.Length == 0)
            return "请至少抽取一张牌";

        var reading = new System.Text.StringBuilder();
        reading.AppendLine($"=== {spreadType}牌阵解读 ===");
        reading.AppendLine();

        switch (spreadType)
        {
            case "单张牌":
                reading.AppendLine("【单张牌占卜】");
                reading.AppendLine(FormatDetailedReading(cards[0], "当前状况"));
                break;

            case "三张牌":
                reading.AppendLine("【三张牌阵 - 过去、现在、未来】");
                reading.AppendLine(FormatDetailedReading(cards[0], "过去（影响因素）"));
                reading.AppendLine();
                reading.AppendLine(FormatDetailedReading(cards[1], "现在（当前状况）"));
                reading.AppendLine();
                reading.AppendLine(FormatDetailedReading(cards[2], "未来（发展趋势）"));
                break;

            case "凯尔特十字":
                reading.AppendLine("【凯尔特十字牌阵】");
                reading.AppendLine(FormatDetailedReading(cards[0], "1. 现状（核心问题）"));
                reading.AppendLine();
                reading.AppendLine(FormatDetailedReading(cards[1], "2. 阻碍/挑战"));
                reading.AppendLine();
                reading.AppendLine(FormatDetailedReading(cards[2], "3. 过去基础"));
                reading.AppendLine();
                reading.AppendLine(FormatDetailedReading(cards[3], "4. 近期过去"));
                reading.AppendLine();
                reading.AppendLine(FormatDetailedReading(cards[4], "5. 最好结果"));
                reading.AppendLine();
                reading.AppendLine(FormatDetailedReading(cards[5], "6. 近期未来"));
                reading.AppendLine();
                reading.AppendLine(FormatDetailedReading(cards[6], "7. 自我状态"));
                reading.AppendLine();
                reading.AppendLine(FormatDetailedReading(cards[7], "8. 环境影响"));
                reading.AppendLine();
                reading.AppendLine(FormatDetailedReading(cards[8], "9. 希望/恐惧"));
                reading.AppendLine();
                reading.AppendLine(FormatDetailedReading(cards[9], "10. 最终结果"));
                break;

            case "关系牌阵":
                reading.AppendLine("【关系牌阵】");
                reading.AppendLine(FormatDetailedReading(cards[0], "你在这段关系中的状态"));
                reading.AppendLine();
                reading.AppendLine(FormatDetailedReading(cards[1], "对方在这段关系中的状态"));
                reading.AppendLine();
                reading.AppendLine(FormatDetailedReading(cards[2], "关系的现状"));
                reading.AppendLine();
                reading.AppendLine(FormatDetailedReading(cards[3], "关系的挑战"));
                reading.AppendLine();
                reading.AppendLine(FormatDetailedReading(cards[4], "关系的潜力"));
                break;

            case "事业牌阵":
                reading.AppendLine("【事业牌阵】");
                reading.AppendLine(FormatDetailedReading(cards[0], "当前事业状况"));
                reading.AppendLine();
                reading.AppendLine(FormatDetailedReading(cards[1], "你的优势/资源"));
                reading.AppendLine();
                reading.AppendLine(FormatDetailedReading(cards[2], "面临的挑战"));
                reading.AppendLine();
                reading.AppendLine(FormatDetailedReading(cards[3], "建议行动"));
                reading.AppendLine();
                reading.AppendLine(FormatDetailedReading(cards[4], "可能结果"));
                break;

            default:
                for (int i = 0; i < cards.Length; i++)
                {
                    reading.AppendLine(FormatDetailedReading(cards[i], $"第{i + 1}张牌"));
                    if (i < cards.Length - 1) reading.AppendLine();
                }
                break;
        }

        reading.AppendLine();
        reading.AppendLine("=== 综合建议 ===");
        reading.AppendLine(GetOverallAdvice(cards));

        return reading.ToString();
    }

    public string GetLoveReading(TarotCard card)
    {
        var meaning = card.IsUpright ? card.LoveReading.Upright : card.LoveReading.Reversed;
        return $"【{card.Name}】{(card.IsUpright ? "正位" : "逆位")}\n{meaning}";
    }

    public string GetCareerReading(TarotCard card)
    {
        var meaning = card.IsUpright ? card.CareerReading.Upright : card.CareerReading.Reversed;
        return $"【{card.Name}】{(card.IsUpright ? "正位" : "逆位")}\n{meaning}";
    }

    public string GetWealthReading(TarotCard card)
    {
        var meaning = card.IsUpright ? card.WealthReading.Upright : card.WealthReading.Reversed;
        return $"【{card.Name}】{(card.IsUpright ? "正位" : "逆位")}\n{meaning}";
    }

    public string GetHealthReading(TarotCard card)
    {
        var meaning = card.IsUpright ? card.HealthReading.Upright : card.HealthReading.Reversed;
        return $"【{card.Name}】{(card.IsUpright ? "正位" : "逆位")}\n{meaning}";
    }

    public List<TarotCard> GetAllCards()
    {
        return _cards;
    }

    public string[] GetAvailableSpreads()
    {
        return new[] { "单张牌", "三张牌", "凯尔特十字", "关系牌阵", "事业牌阵" };
    }

    private string FormatDetailedReading(TarotCard card, string position)
    {
        var sb = new System.Text.StringBuilder();
        sb.AppendLine($"【{position}】{card.Name} {(card.IsUpright ? "(正位)" : "(逆位)")}");
        sb.AppendLine($"元素：{card.Element} | 行星：{card.Planet} | 原型：{card.Archetype}");
        sb.AppendLine($"关键词：{card.Keywords}");
        sb.AppendLine($"基本含义：{card.GetCurrentMeaning()}");
        sb.AppendLine($"建议：{card.Advice}");
        return sb.ToString();
    }

    private string GetOverallAdvice(TarotCard[] cards)
    {
        int uprightCount = cards.Count(c => c.IsUpright);
        int reversedCount = cards.Length - uprightCount;

        var sb = new System.Text.StringBuilder();

        if (reversedCount == 0)
        {
            sb.AppendLine("所有牌均为正位，预示能量顺畅流动，事情发展顺利，保持当前方向即可。");
        }
        else if (uprightCount == 0)
        {
            sb.AppendLine("所有牌均为逆位，提示需要反思和调整，可能存在内在阻碍需要面对。");
        }
        else if (uprightCount > reversedCount)
        {
            sb.AppendLine("正位牌较多，整体趋势向好，但需注意逆位牌提示的问题。");
        }
        else
        {
            sb.AppendLine("逆位牌较多，建议谨慎行事，多听取他人意见，避免冲动决策。");
        }

        // 分析元素分布
        var elements = cards.Select(c => c.Element).Where(e => !string.IsNullOrEmpty(e)).ToList();
        if (elements.Any())
        {
            sb.AppendLine();
            sb.AppendLine("元素分析：");
            var elementCounts = elements.GroupBy(e => e).Select(g => $"{g.Key}:{g.Count()}");
            sb.AppendLine(string.Join(" ", elementCounts));
        }

        return sb.ToString();
    }

    private List<TarotCard> InitializeCards()
    {
        return new List<TarotCard>
        {
            new() {
                Number = 0, Name = "愚者",
                Keywords = "新的开始、冒险、纯真、自由、信任",
                Element = "风", Planet = "天王星", HebrewLetter = "א", Archetype = "永恒的孩童",
                UprightMeaning = "愚者代表着新的开始和无限可能。你正站在悬崖边缘，准备踏上未知的旅程。保持开放和乐观的心态，相信直觉的指引。这是一个冒险的时刻，放下恐惧，拥抱自由。",
                ReversedMeaning = "可能过于冲动或缺乏计划，盲目冒险会带来风险。也可能表示恐惧改变，不敢迈出第一步。需要更多思考和准备，避免鲁莽行事。",
                LoveReading = new() {
                    Upright = "一段充满惊喜和冒险的新恋情即将开始。保持开放的心态，享受恋爱的乐趣。单身者可能会遇到意想不到的对象。",
                    Reversed = "感情中可能缺乏承诺或过于轻率。需要认真对待感情，避免玩弄他人或被玩弄。"
                },
                CareerReading = new() {
                    Upright = "新的工作机会或项目即将出现。勇于尝试新事物，不要害怕从零开始。创业的好时机。",
                    Reversed = "工作中可能缺乏规划或过于冒险。需要更实际地评估风险，避免盲目跳槽。"
                },
                WealthReading = new() {
                    Upright = "财运有新的转机，可能有意外之财。适合尝试新的投资方式，但要量力而行。",
                    Reversed = "财务上可能因冲动而损失。避免高风险投资，谨慎处理金钱事务。"
                },
                HealthReading = new() {
                    Upright = "精力充沛，适合开始新的健康计划或运动项目。保持乐观心态有益健康。",
                    Reversed = "可能因过度冒险而受伤。注意运动安全，避免鲁莽行为。"
                },
                Advice = "相信直觉，勇敢迈出第一步，但也要保持警觉。"
            },
            new() {
                Number = 1, Name = "魔术师",
                Keywords = "创造力、意志力、显化、专注、行动",
                Element = "风", Planet = "水星", HebrewLetter = "ב", Archetype = "魔法师",
                UprightMeaning = "魔术师拥有将想法转化为现实的能力。你拥有实现目标所需的所有资源和工具——意志、知识、物质和精神力量。现在是采取行动、展现才华的最佳时机。专注于你的目标，运用你的技能，成功就在眼前。",
                ReversedMeaning = "可能存在自我怀疑，不相信自己的能力。或者能力被误用，操纵他人。也可能表示缺乏专注力，资源分散，无法有效利用现有条件。",
                LoveReading = new() {
                    Upright = "你有能力创造理想的爱情关系。主动表达感情，展现魅力，爱情会如你所愿。",
                    Reversed = "感情中可能存在欺骗或操纵。需要诚实面对自己和对方，避免玩弄感情。"
                },
                CareerReading = new() {
                    Upright = "展现你的专业技能和才华，成功的机会就在眼前。适合谈判、演讲或展示项目。",
                    Reversed = "可能缺乏自信或技能不足。需要提升专业能力，避免在工作中弄虚作假。"
                },
                WealthReading = new() {
                    Upright = "通过智慧和努力可以创造丰厚回报。适合开展新的商业计划或投资。",
                    Reversed = "可能因贪婪或欺诈而损失。避免投机取巧，诚实经营才是正道。"
                },
                HealthReading = new() {
                    Upright = "身心状态良好，有能力通过意志力改善健康。适合开始新的健康计划。",
                    Reversed = "可能因过度使用脑力而疲惫。注意休息，避免精神紧张。"
                },
                Advice = "相信自己的能力，集中精神，将想法付诸行动。"
            },
            new() {
                Number = 2, Name = "女祭司",
                Keywords = "直觉、神秘、内在智慧、潜意识、静默",
                Element = "水", Planet = "月亮", HebrewLetter = "ג", Archetype = "神秘女性",
                UprightMeaning = "女祭司坐在智慧的殿堂前，守护着潜意识的奥秘。她邀请你向内探索，相信直觉和内在声音。答案不在外界，而在你心中。保持静默、冥想和觉察，让内在的智慧浮现。神秘的力量正在运作，等待合适的时机揭晓。",
                ReversedMeaning = "可能忽视了内心的声音，或者过于情绪化而缺乏理性。也可能表示秘密被隐藏，直觉被压抑，或者过度沉迷于幻想世界而脱离现实。",
                LoveReading = new() {
                    Upright = "倾听内心的声音，相信直觉对感情的指引。一段神秘而深刻的关系正在发展。",
                    Reversed = "感情中可能有隐瞒或秘密。需要坦诚沟通，避免猜疑和误解。"
                },
                CareerReading = new() {
                    Upright = "运用直觉和内在智慧解决工作难题。适合研究、分析或需要洞察力的工作。",
                    Reversed = "可能因缺乏信息而做出错误决策。需要收集更多资料，避免凭感觉行事。"
                },
                WealthReading = new() {
                    Upright = "财运需要耐心等待，不宜急于行动。暗中可能有好的投资机会在酝酿。",
                    Reversed = "可能因信息不足而做出错误投资。需要更多调查研究，避免盲目跟风。"
                },
                HealthReading = new() {
                    Upright = "关注身体的微妙信号，相信直觉对健康问题的判断。适合静养和冥想。",
                    Reversed = "可能忽视了身体的警告信号。需要及时就医检查，不要拖延。"
                },
                Advice = "静心聆听内在的声音，相信直觉的指引，等待合适的时机。"
            },
            new() {
                Number = 3, Name = "皇后",
                Keywords = "丰饶、母性、创造力、滋养、感官享受",
                Element = "土", Planet = "金星", HebrewLetter = "ד", Archetype = "大地母亲",
                UprightMeaning = "皇后是丰饶和滋养的象征，代表着创造力、母性和丰盛。她邀请你享受生活中的美好，关爱自己和他人。这是一个充满创造力和生产力的时期，你的努力将带来丰硕的成果。与大自然连接，感受生命的丰盛。",
                ReversedMeaning = "可能过于依赖他人或缺乏自我价值感，需要建立独立性。也可能表示创造力受阻，或者过度追求物质享受而忽视精神需求。",
                LoveReading = new() {
                    Upright = "一段充满滋养和关爱的关系。享受爱情的甜蜜，给予和接受爱的能量。",
                    Reversed = "感情中可能过于依赖或控制。需要建立健康的边界，保持独立性。"
                },
                CareerReading = new() {
                    Upright = "工作成果丰硕，项目顺利发展。适合创意工作或需要耐心的长期项目。",
                    Reversed = "可能因缺乏自信而错失机会。相信自己的能力，展现创造力。"
                },
                WealthReading = new() {
                    Upright = "财运亨通，收入稳定增长。适合投资与美学、艺术相关的领域。",
                    Reversed = "可能因过度消费而财务紧张。需要理性消费，建立财务规划。"
                },
                HealthReading = new() {
                    Upright = "身体健康，精力充沛。适合怀孕或调养身体，享受生活的乐趣。",
                    Reversed = "可能因过度放纵而影响健康。注意饮食平衡，避免过度享受。"
                },
                Advice = "享受生活的美好，滋养自己和他人，相信丰盛会自然到来。"
            },
            new() {
                Number = 4, Name = "皇帝",
                Keywords = "权威、结构、父性、秩序、掌控",
                Element = "火", Planet = "火星", HebrewLetter = "ה", Archetype = "统治者",
                UprightMeaning = "皇帝代表着权威、结构和秩序。他邀请你建立稳固的基础，运用理性和逻辑解决问题。展现领导力和决断力，为自己和他人设立清晰的边界。通过自律和规划，你可以建立持久的成功。",
                ReversedMeaning = "可能过于专制或缺乏灵活性，需要平衡权威与同理心。也可能表示缺乏自信，无法建立必要的结构和秩序。",
                LoveReading = new() {
                    Upright = "关系中需要建立清晰的结构和责任。成熟稳重的伴侣会带来安全感。",
                    Reversed = "感情中可能过于控制或专制。需要给予对方更多空间和尊重。"
                },
                CareerReading = new() {
                    Upright = "展现领导才能，建立有效的工作体系。适合管理职位或需要决策的工作。",
                    Reversed = "可能因过于专制而失去团队支持。需要学习授权和倾听他人意见。"
                },
                WealthReading = new() {
                    Upright = "通过稳健的规划和管理积累财富。适合长期投资，建立财务安全网。",
                    Reversed = "可能因控制欲过强而错失投资机会。需要灵活应对市场变化。"
                },
                HealthReading = new() {
                    Upright = "身体强健，适合制定严格的健康计划并坚持执行。",
                    Reversed = "可能因工作压力而影响健康。需要学会放松，避免过度紧张。"
                },
                Advice = "建立秩序和结构，运用理性思考，但保持适度的灵活性。"
            },
            new() {
                Number = 5, Name = "教皇",
                Keywords = "传统、信仰、指导、教育、精神导师",
                Element = "土", Planet = "木星", HebrewLetter = "ו", Archetype = "精神导师",
                UprightMeaning = "教皇代表着传统、信仰和精神指导。他邀请你寻求智慧和指导，尊重既定的规则和价值观。向有经验的人学习，遵循经过验证的方法。这是一个适合学习、教育和精神成长的时期。",
                ReversedMeaning = "可能过于墨守成规或盲目跟随，需要发展自己的独立思考。也可能表示反抗传统，或者遇到虚伪的权威人物。",
                LoveReading = new() {
                    Upright = "传统价值观在关系中扮演重要角色。可能通过长辈介绍认识对象，或关系走向婚姻。",
                    Reversed = "可能因传统观念束缚而感情受阻。需要平衡传统与个人需求。"
                },
                CareerReading = new() {
                    Upright = "向经验丰富的前辈学习，遵循行业规范。适合教育、咨询或传统行业。",
                    Reversed = "可能因固守旧方法而错失创新机会。需要开放心态，接受新观念。"
                },
                WealthReading = new() {
                    Upright = "遵循传统的理财方式，稳健投资。可能得到长辈或专家的经济支持。",
                    Reversed = "可能因盲目跟随他人建议而损失。需要独立判断，谨慎投资。"
                },
                HealthReading = new() {
                    Upright = "遵循传统医学或专家建议，按时治疗。适合寻求专业医疗指导。",
                    Reversed = "可能因忽视专业建议而延误治疗。需要信任医生，遵循治疗方案。"
                },
                Advice = "尊重传统智慧，向有经验的人学习，但保持独立思考的能力。"
            },
            new() {
                Number = 6, Name = "恋人",
                Keywords = "爱情、选择、和谐、结合、价值观",
                Element = "风", Planet = "金星", HebrewLetter = "ז", Archetype = "灵魂伴侣",
                UprightMeaning = "恋人代表着爱情、和谐与重要的选择。这不仅关乎浪漫关系，也关乎价值观的调和与人生方向的抉择。跟随内心真实的渴望，追求和谐与平衡。这是一个做出重要决定的时刻，选择符合你内心真实需求的道路。",
                ReversedMeaning = "关系中可能存在不和谐，或者面临困难的选择。价值观冲突，或者因冲动而做出错误决定。需要重新审视自己的真实需求。",
                LoveReading = new() {
                    Upright = "深刻的爱情关系，灵魂伴侣的连接。需要在爱情中做出重要选择，跟随内心。",
                    Reversed = "感情中可能存在价值观冲突或第三者介入。需要诚实面对关系中的问题。"
                },
                CareerReading = new() {
                    Upright = "需要在职业道路上做出重要选择。选择与个人价值观相符的工作方向。",
                    Reversed = "可能因冲动而做出错误的职业决定。需要深思熟虑，不要急于决定。"
                },
                WealthReading = new() {
                    Upright = "财务决策需要与价值观一致。可能因合作而获得收益。",
                    Reversed = "可能因感情用事而做出错误投资。需要理性分析，避免冲动消费。"
                },
                HealthReading = new() {
                    Upright = "身心和谐，健康状况良好。适合与伴侣一起进行健康活动。",
                    Reversed = "可能因感情问题影响健康。需要处理情绪问题，保持身心平衡。"
                },
                Advice = "倾听内心的声音，做出符合真实自我的选择，追求和谐与平衡。"
            },
            new() {
                Number = 7, Name = "战车",
                Keywords = "意志力、胜利、控制、决心、前进",
                Element = "水", Planet = "月亮", HebrewLetter = "ח", Archetype = "征服者",
                UprightMeaning = "战车代表着通过坚定的意志和自律达成目标。驾驭内在对立的力量，克服挑战，取得胜利。保持专注和决心，不要被外界干扰。你有能力克服任何障碍，只要保持正确的方向和控制。",
                ReversedMeaning = "可能缺乏方向感或控制欲过强，需要找到平衡。也可能表示冲动行事，缺乏计划，或者内在冲突导致无法前进。",
                LoveReading = new() {
                    Upright = "主动追求爱情，通过努力赢得对方的心。关系中需要克服一些障碍。",
                    Reversed = "可能因过于强势而吓跑对方。需要学会柔和，给予对方空间。"
                },
                CareerReading = new() {
                    Upright = "通过努力和决心取得职业成功。适合竞争激烈的环境，展现你的实力。",
                    Reversed = "可能因缺乏方向而事业停滞。需要明确目标，制定清晰的计划。"
                },
                WealthReading = new() {
                    Upright = "通过积极进取获得财务成功。适合主动寻找投资机会，但要控制风险。",
                    Reversed = "可能因冲动投资而损失。需要冷静分析，避免盲目跟风。"
                },
                HealthReading = new() {
                    Upright = "意志力强，有能力克服健康问题。适合进行有挑战性的运动。",
                    Reversed = "可能因过度消耗而身体疲惫。需要注意休息，避免过度运动。"
                },
                Advice = "保持坚定的意志，驾驭对立的力量，朝着目标勇往直前。"
            },
            new() {
                Number = 8, Name = "力量",
                Keywords = "勇气、耐心、内在力量、同情心、温柔",
                Element = "火", Planet = "太阳", HebrewLetter = "ט", Archetype = "勇者",
                UprightMeaning = "力量代表着以柔克刚，用耐心和同情心化解困难。真正的力量不是强制，而是内在的平静和自信。相信内在的力量，用爱和理解而非暴力来解决问题。你有能力驯服内心的野兽，展现真正的勇气。",
                ReversedMeaning = "可能感到无力或缺乏自信，需要重新连接内在的力量。也可能表示压抑情绪，或者对自己过于苛刻。",
                LoveReading = new() {
                    Upright = "用温柔和耐心经营感情，以柔克刚。展现内在的力量和自信，吸引对方。",
                    Reversed = "可能因缺乏安全感而在感情中过度控制。需要建立自信，相信自己是值得被爱的。"
                },
                CareerReading = new() {
                    Upright = "用耐心和毅力克服工作困难。适合需要同理心和沟通技巧的工作。",
                    Reversed = "可能因缺乏自信而错失机会。相信自己的能力，勇敢展现才华。"
                },
                WealthReading = new() {
                    Upright = "通过稳健和耐心积累财富。避免冲动投资，长期持有会带来回报。",
                    Reversed = "可能因焦虑而做出错误财务决定。需要冷静分析，不要被恐惧支配。"
                },
                HealthReading = new() {
                    Upright = "身心和谐，内在力量强大。适合瑜伽、冥想等温和的运动方式。",
                    Reversed = "可能因情绪压抑而影响健康。需要释放情绪，寻求心理支持。"
                },
                Advice = "相信内在的力量，用温柔和耐心化解困难，展现真正的勇气。"
            },
            new() {
                Number = 9, Name = "隐者",
                Keywords = "内省、独处、寻求真理、智慧、指引",
                Element = "土", Planet = "水星", HebrewLetter = "י", Archetype = "智者",
                UprightMeaning = "隐者代表着退后一步进行反思，在独处中寻找答案。智慧来自内在的探索，而非外界的喧嚣。暂时远离社交，给自己时间和空间进行深度思考。你可能会找到一位导师，或者成为他人的指引。",
                ReversedMeaning = "可能过于孤立或逃避，需要平衡独处与社交。也可能表示拒绝反省，或者过度沉溺于孤独而与世隔绝。",
                LoveReading = new() {
                    Upright = "需要独处时间来思考感情问题。单身者可能在独自旅行或学习中遇到缘分。",
                    Reversed = "可能因过度孤立而错过爱情机会。需要走出舒适区，主动社交。"
                },
                CareerReading = new() {
                    Upright = "需要独立思考和深入研究。适合研究、写作或需要专注的工作。",
                    Reversed = "可能因拒绝合作而影响事业发展。需要学会团队协作。"
                },
                WealthReading = new() {
                    Upright = "财务决策需要独立思考，不要盲目跟随他人。适合长期稳健投资。",
                    Reversed = "可能因信息闭塞而错失投资机会。需要多了解市场动态。"
                },
                HealthReading = new() {
                    Upright = "需要静养和独处来恢复身心健康。适合冥想、瑜伽等静修活动。",
                    Reversed = "可能因过度孤立而影响心理健康。需要保持适度的社交活动。"
                },
                Advice = "给自己独处的时间，向内探索，智慧来自内在的宁静。"
            },
            new() {
                Number = 10, Name = "命运之轮",
                Keywords = "变化、周期、命运、转折、机遇",
                Element = "火", Planet = "木星", HebrewLetter = "כ", Archetype = "命运",
                UprightMeaning = "命运之轮转动，生命中的转折点已经到来。顺应变化的潮流，抓住新的机会。好运正在降临，但不要忘记变化是永恒的。保持开放和适应性，在顺境时积累，在逆境时坚持。",
                ReversedMeaning = "可能抗拒变化或感到命运不济，需要接受生命的起伏。也可能表示错过机会，或者外部环境的阻碍。",
                LoveReading = new() {
                    Upright = "感情进入新的阶段，可能有重要的转折。顺应变化，接受命运的安排。",
                    Reversed = "感情可能遭遇外部阻碍或变故。需要保持耐心，等待时机好转。"
                },
                CareerReading = new() {
                    Upright = "事业迎来转机，新的机会出现。抓住时机，顺势而为。",
                    Reversed = "可能遭遇事业低谷或外部阻碍。需要坚持，等待运势好转。"
                },
                WealthReading = new() {
                    Upright = "财运转好，可能有意外之财。适合把握投资机会，但要见好就收。",
                    Reversed = "可能遭遇财务损失或投资失败。需要保守理财，等待时机。"
                },
                HealthReading = new() {
                    Upright = "健康状况好转，或找到有效的治疗方法。保持乐观心态。",
                    Reversed = "可能健康状况起伏不定。需要耐心治疗，相信会好转。"
                },
                Advice = "顺应生命的变化，在顺境时感恩，在逆境时坚持，相信一切都会过去。"
            },
            new() {
                Number = 11, Name = "正义",
                Keywords = "公正、真理、因果、责任、平衡",
                Element = "风", Planet = "金星", HebrewLetter = "ל", Archetype = "法官",
                UprightMeaning = "正义代表着公正和平衡将占上风。为自己的行为负责，做出明智的决定。因果循环，你种下的因终将结果。在做出重要决定时，运用理性和客观分析，寻求真理和公平。",
                ReversedMeaning = "可能存在不公正或逃避责任，需要面对真相。也可能表示过于苛刻，或者法律纠纷。",
                LoveReading = new() {
                    Upright = "关系中需要公平和诚实。过去的付出将得到回报，建立平等的关系。",
                    Reversed = "感情中可能存在不公平或欺骗。需要面对真相，做出公正的决定。"
                },
                CareerReading = new() {
                    Upright = "工作中将得到公正对待。适合法律、仲裁或需要公平判断的工作。",
                    Reversed = "可能遭遇不公正待遇或职场纠纷。需要维护自己的权益，寻求公正。"
                },
                WealthReading = new() {
                    Upright = "财务决策需要公正客观。过去的投资将得到应有的回报。",
                    Reversed = "可能遭遇财务纠纷或不公平交易。需要谨慎处理合同和法律事务。"
                },
                HealthReading = new() {
                    Upright = "健康状况将得到公正评估。适合进行全面体检，了解真实状况。",
                    Reversed = "可能因忽视健康问题而导致后果。需要诚实面对身体状况。"
                },
                Advice = "为自己的行为负责，做出公正的决定，相信因果循环的道理。"
            },
            new() {
                Number = 12, Name = "倒吊人",
                Keywords = "牺牲、暂停、新视角、放下、等待",
                Element = "水", Planet = "海王星", HebrewLetter = "מ", Archetype = "牺牲者",
                UprightMeaning = "倒吊人邀请你从不同角度看待情况，可能需要暂时的牺牲或等待。放下控制，接受现状，在静止中获得新的洞见。有时候，暂停和等待比盲目行动更有智慧。通过改变视角，你会发现新的解决方案。",
                ReversedMeaning = "可能抗拒必要的改变，或者无谓地牺牲自己。也可能表示拖延过久，错失行动时机。",
                LoveReading = new() {
                    Upright = "感情需要暂停和反思。可能需要暂时的牺牲来换取长远的幸福。",
                    Reversed = "可能因固执己见而感情受阻。需要换位思考，理解对方。"
                },
                CareerReading = new() {
                    Upright = "事业需要暂停和重新评估。可能需要接受暂时的挫折来换取长远发展。",
                    Reversed = "可能因抗拒改变而事业停滞。需要接受现实，寻找新的方向。"
                },
                WealthReading = new() {
                    Upright = "财务需要耐心等待。可能需要暂时的牺牲来实现长期目标。",
                    Reversed = "可能因冲动而损失。需要冷静思考，避免无谓的牺牲。"
                },
                HealthReading = new() {
                    Upright = "需要暂停忙碌，关注健康。可能需要调整生活方式，接受暂时的不便。",
                    Reversed = "可能因拖延而延误治疗。需要及时就医，不要忽视健康问题。"
                },
                Advice = "放下控制，从不同角度看待问题，在暂停中获得新的洞见。"
            },
            new() {
                Number = 13, Name = "死神",
                Keywords = "结束、转变、新生、放下、重生",
                Element = "水", Planet = "冥王星", HebrewLetter = "נ", Archetype = "转化者",
                UprightMeaning = "死神不是物理死亡的预示，而是转变和重生的象征。旧的阶段必须结束，新的开始才能到来。接受转变的必要性，放下过去，拥抱新生。这是深刻的转化时刻，虽然痛苦但必要。",
                ReversedMeaning = "可能抗拒结束或害怕改变，需要学会放手。也可能表示转变受阻，或者拖延不可避免的改变。",
                LoveReading = new() {
                    Upright = "一段关系可能结束，但这为新的开始创造了空间。接受转变，迎接新生。",
                    Reversed = "可能因害怕失去而 cling to 不健康的关系。需要学会放手，接受结束。"
                },
                CareerReading = new() {
                    Upright = "旧的工作或项目即将结束，新的机会正在酝酿。接受转变，迎接挑战。",
                    Reversed = "可能因抗拒改变而错失新机会。需要放下过去，拥抱变化。"
                },
                WealthReading = new() {
                    Upright = "旧的财务模式需要结束，新的理财方式将带来转机。",
                    Reversed = "可能因固守旧习惯而财务受阻。需要改变理财观念，接受新方法。"
                },
                HealthReading = new() {
                    Upright = "旧的健康问题将得到解决，新的健康习惯将带来转机。",
                    Reversed = "可能因拒绝改变生活方式而影响健康。需要接受必要的改变。"
                },
                Advice = "接受结束的必要性，放下过去，相信转变会带来新生。"
            },
            new() {
                Number = 14, Name = "节制",
                Keywords = "平衡、调和、耐心、中庸、融合",
                Element = "火", Planet = "木星", HebrewLetter = "ס", Archetype = "炼金术士",
                UprightMeaning = "节制代表着寻找中庸之道，平衡对立面，耐心和适度带来和谐。将不同的元素融合在一起，创造新的和谐。避免极端，寻求平衡。这是一个整合和调和的时期，通过耐心和适度达成目标。",
                ReversedMeaning = "可能过度或不足，需要重新找到平衡点。也可能表示极端行为，或者缺乏耐心。",
                LoveReading = new() {
                    Upright = "关系中需要平衡和调和。给予和接受要适度，避免极端。",
                    Reversed = "可能因过度付出或索取而关系失衡。需要找到平衡点。"
                },
                CareerReading = new() {
                    Upright = "工作中需要平衡各方面需求。适合协调、整合不同类型的工作。",
                    Reversed = "可能因工作过度或不足而失衡。需要调整工作节奏。"
                },
                WealthReading = new() {
                    Upright = "财务需要平衡收支，适度消费和储蓄。避免极端的投资行为。",
                    Reversed = "可能因过度消费或过于吝啬而财务失衡。需要理性规划。"
                },
                HealthReading = new() {
                    Upright = "身心需要平衡，适度运动和休息。避免过度或不足。",
                    Reversed = "可能因生活不规律而影响健康。需要建立平衡的生活方式。"
                },
                Advice = "寻求中庸之道，平衡对立面，耐心和适度会带来和谐。"
            },
            new() {
                Number = 15, Name = "恶魔",
                Keywords = "束缚、欲望、物质主义、成瘾、阴影",
                Element = "土", Planet = "土星", HebrewLetter = "ע", Archetype = "阴影",
                UprightMeaning = "恶魔代表着意识到自我设限的模式，摆脱不健康的依赖和束缚。你可能感到被物质、欲望或关系所束缚，但这些锁链其实是你自己加上的。认识到束缚的本质，你就有能力解脱。",
                ReversedMeaning = "可能陷入成瘾或负面模式，需要寻求帮助解脱。也可能表示即将摆脱束缚，获得自由。",
                LoveReading = new() {
                    Upright = "关系中可能存在不健康的依赖或控制。需要认识到问题，寻求解脱。",
                    Reversed = "即将从不健康的关系中解脱。或者需要警惕关系中的控制倾向。"
                },
                CareerReading = new() {
                    Upright = "可能因工作而忽视其他重要事物。需要平衡工作与生活，摆脱过度工作的束缚。",
                    Reversed = "即将从压抑的工作环境中解脱。或者需要警惕职场中的不健康竞争。"
                },
                WealthReading = new() {
                    Upright = "可能被物质欲望所束缚。需要认识到金钱不是一切，寻求真正的满足。",
                    Reversed = "即将摆脱财务困境。或者需要警惕过度消费和债务陷阱。"
                },
                HealthReading = new() {
                    Upright = "可能因不良习惯而影响健康。需要认识到问题，寻求改变。",
                    Reversed = "即将摆脱健康问题。或者需要警惕成瘾行为对健康的影响。"
                },
                Advice = "认识到束缚的本质，你有能力解脱自己，摆脱不健康的依赖。"
            },
            new() {
                Number = 16, Name = "塔",
                Keywords = "突变、觉醒、破坏、崩溃、启示",
                Element = "火", Planet = "火星", HebrewLetter = "פ", Archetype = "毁灭者",
                UprightMeaning = "塔代表着突然的变化打破旧有结构，虽然痛苦但带来必要的觉醒。建立在虚假基础上的事物将崩塌，但这是为了重建更坚固的基础。接受这个剧变，它将带来深刻的启示和成长。",
                ReversedMeaning = "可能避免必要的改变，或者经历内在的动荡。也可能表示灾难被避免，或者渐进式的改变而非突变。",
                LoveReading = new() {
                    Upright = "关系可能遭遇突然的变化或危机。虽然痛苦，但这是重建更健康关系的机会。",
                    Reversed = "可能避免了关系的破裂，但问题仍然存在。需要面对和解决根本问题。"
                },
                CareerReading = new() {
                    Upright = "事业可能遭遇突然的变故或重组。虽然动荡，但这是转型的机会。",
                    Reversed = "可能避免了事业的重大挫折，但需要警惕潜在的问题。"
                },
                WealthReading = new() {
                    Upright = "财务可能遭遇突然的损失。需要接受现实，重新开始积累。",
                    Reversed = "可能避免了重大财务损失，但需要审视财务结构的安全性。"
                },
                HealthReading = new() {
                    Upright = "可能遭遇突发的健康问题。需要及时就医，接受必要的治疗。",
                    Reversed = "可能避免了严重的健康危机，但需要关注身体的警告信号。"
                },
                Advice = "接受必要的改变，虽然痛苦但会带来觉醒和成长，重建更坚固的基础。"
            },
            new() {
                Number = 17, Name = "星星",
                Keywords = "希望、灵感、宁静、疗愈、信心",
                Element = "风", Planet = "天王星", HebrewLetter = "צ", Archetype = "希望",
                UprightMeaning = "星星代表着保持希望和信念，宇宙在支持你，相信美好的未来。经过塔的考验后，星星带来疗愈和宁静。 reconnect with your inner light，相信你的愿望会实现。这是一个充满灵感和创造力的时期。",
                ReversedMeaning = "可能失去信心或感到绝望，需要重新点燃希望。也可能表示脱离现实，过度理想化。",
                LoveReading = new() {
                    Upright = "爱情充满希望，愿望即将实现。保持信心和耐心，美好的关系正在发展。",
                    Reversed = "可能因失去信心而对爱情悲观。需要重新点燃希望，相信爱情。"
                },
                CareerReading = new() {
                    Upright = "事业前景光明，创意和灵感涌现。相信自己的能力，追求梦想。",
                    Reversed = "可能因缺乏信心而错失机会。需要相信自己的梦想，勇敢追求。"
                },
                WealthReading = new() {
                    Upright = "财务前景乐观，可能有意外收获。保持信心，财富会自然流动。",
                    Reversed = "可能因悲观而错失投资机会。需要保持积极心态，相信财运会好转。"
                },
                HealthReading = new() {
                    Upright = "身心正在疗愈，健康状况好转。保持乐观心态，相信会康复。",
                    Reversed = "可能因情绪低落而影响健康。需要重新点燃希望，积极面对治疗。"
                },
                Advice = "保持希望和信念， reconnect with your inner light，相信美好的未来。"
            },
            new() {
                Number = 18, Name = "月亮",
                Keywords = "幻觉、恐惧、潜意识、直觉、神秘",
                Element = "水", Planet = "月亮", HebrewLetter = "ק", Archetype = "梦境",
                UprightMeaning = "月亮代表着面对内心的恐惧和不确定性，信任直觉穿越迷雾。事情可能不像表面看起来那样，需要深入探索潜意识。虽然感到不安和困惑，但相信你的直觉会指引你找到真相。",
                ReversedMeaning = "可能被幻觉或恐惧困扰，需要澄清真相。也可能表示恐惧被释放，或者真相大白。",
                LoveReading = new() {
                    Upright = "感情中可能存在误解或隐藏的信息。需要深入沟通，澄清真相。",
                    Reversed = "感情中的误解即将澄清。或者需要警惕欺骗和不诚实。"
                },
                CareerReading = new() {
                    Upright = "工作中可能存在隐藏的问题或不确定性。需要深入调查，相信直觉。",
                    Reversed = "工作中的迷雾即将散去。或者需要警惕职场中的欺骗。"
                },
                WealthReading = new() {
                    Upright = "财务情况可能不明确，需要谨慎投资。避免被表面现象迷惑。",
                    Reversed = "财务真相即将大白。或者需要警惕投资陷阱和欺诈。"
                },
                HealthReading = new() {
                    Upright = "可能因焦虑或恐惧而影响健康。需要面对内心的恐惧，寻求心理支持。",
                    Reversed = "心理健康状况好转。或者需要警惕因恐惧而延误治疗。"
                },
                Advice = "面对内心的恐惧，相信直觉穿越迷雾，真相终将大白。"
            },
            new() {
                Number = 19, Name = "太阳",
                Keywords = "快乐、成功、活力、清晰、喜悦",
                Element = "火", Planet = "太阳", HebrewLetter = "ר", Archetype = "光明",
                UprightMeaning = "太阳代表着充满喜悦和成功的时期，一切都明朗化，享受生命的礼物。这是塔罗牌中最积极的一张，预示着成功、快乐和活力。你的努力得到回报，一切都朝着最好的方向发展。享受这个美好的时刻！",
                ReversedMeaning = "可能暂时的挫折或缺乏自信，但阳光终将回归。也可能表示过度自信，或者小问题被放大。",
                LoveReading = new() {
                    Upright = "爱情充满阳光和快乐，关系和谐美满。享受爱情的甜蜜时光。",
                    Reversed = "可能因小问题而影响感情。需要保持乐观，相信爱情的力量。"
                },
                CareerReading = new() {
                    Upright = "事业达到高峰，成功和认可即将到来。展现你的才华，享受成就。",
                    Reversed = "可能因小挫折而信心受挫。需要保持积极，成功就在前方。"
                },
                WealthReading = new() {
                    Upright = "财运亨通，收入增加。适合投资，但要保持理性。",
                    Reversed = "可能因小损失而影响信心。需要保持乐观，财运会好转。"
                },
                HealthReading = new() {
                    Upright = "身心充满活力，健康状况极佳。享受生命的美好，保持积极生活方式。",
                    Reversed = "可能因小问题而影响健康。需要保持乐观，积极面对治疗。"
                },
                Advice = "享受生命的美好，保持乐观和喜悦，成功和快乐属于你。"
            },
            new() {
                Number = 20, Name = "审判",
                Keywords = "重生、觉醒、评价、召唤、宽恕",
                Element = "火", Planet = "冥王星", HebrewLetter = "ש", Archetype = "天使",
                UprightMeaning = "审判代表着重要的觉醒时刻，从过去学习，迎接新生的机会。听到内心的召唤，做出改变生活的决定。这是宽恕和释放的时刻，放下过去的包袱，迎接全新的自己。",
                ReversedMeaning = "可能逃避自我反省或拒绝改变，需要面对内心的召唤。也可能表示自我批评过度，或者错过觉醒的机会。",
                LoveReading = new() {
                    Upright = "感情进入新的阶段，旧的问题得到解决。迎接重生的爱情关系。",
                    Reversed = "可能因逃避问题而感情停滞。需要面对过去，才能迎接新生。"
                },
                CareerReading = new() {
                    Upright = "事业迎来重要的转折点，过去的努力得到认可。适合做出重大职业决定。",
                    Reversed = "可能因逃避改变而事业停滞。需要听从内心的召唤，勇敢改变。"
                },
                WealthReading = new() {
                    Upright = "财务决策需要基于过去的经验。可能因过去的投资而获得回报。",
                    Reversed = "可能因过去的错误而影响当前财务状况。需要从中学习，重新开始。"
                },
                HealthReading = new() {
                    Upright = "健康状况好转，旧的健康问题得到解决。迎接充满活力的生活。",
                    Reversed = "可能因忽视过去的健康问题而复发。需要彻底治疗，不要拖延。"
                },
                Advice = "听从内心的召唤，从过去学习，迎接新生的机会，宽恕自己和他人。"
            },
            new() {
                Number = 21, Name = "世界",
                Keywords = "完成、整合、成就、圆满、和谐",
                Element = "土", Planet = "土星", HebrewLetter = "ת", Archetype = "宇宙",
                UprightMeaning = "世界代表着一段旅程的圆满完成，达成目标，感受整体的和谐。你已经完成了重要的周期，收获了成功和成就。这是一个庆祝的时刻，同时也是新旅程的开始。感受与宇宙的连接，一切都是完美的。",
                ReversedMeaning = "可能感到不完整或缺乏结束，需要完成未竟之事。也可能表示延迟完成，或者对成就感到空虚。",
                LoveReading = new() {
                    Upright = "感情达到圆满状态，关系和谐美满。可能走向婚姻或长期承诺。",
                    Reversed = "可能因未完成的事情而影响感情。需要解决遗留问题，才能达到圆满。"
                },
                CareerReading = new() {
                    Upright = "事业目标达成，获得认可和成就。适合庆祝成功，同时规划新的目标。",
                    Reversed = "可能因小细节未完成而影响整体成就。需要关注细节，完成最后的工作。"
                },
                WealthReading = new() {
                    Upright = "财务目标达成，经济状况稳定。适合享受成果，同时规划未来。",
                    Reversed = "可能因小疏忽而影响财务计划的完成。需要仔细检查，确保万无一失。"
                },
                HealthReading = new() {
                    Upright = "健康目标达成，身心和谐。适合庆祝健康的生活方式，继续保持。",
                    Reversed = "可能因忽视小细节而影响健康计划的完成。需要坚持到最后。"
                },
                Advice = "庆祝你的成就，感受圆满和和谐，同时准备迎接新的旅程。"
            }
        };
    }
}
