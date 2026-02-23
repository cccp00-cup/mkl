using System.Security.Cryptography;
using System.Text;

namespace DivinationSharp.Services;

/// <summary>
/// 计算型占卜服务 - 通过纯数学计算而非随机数进行推演
/// </summary>
public class ComputationalDivinationService : IComputationalDivinationService
{
    /// <summary>
    /// 基于输入计算易经卦象 (1-64)
    /// </summary>
    public int ComputeIChingHexagram(string query, DateTime? time = null)
    {
        var input = $"{query}:{time?.ToString("yyyyMMddHHmmss") ?? DateTime.Now.ToString("yyyyMMddHHmmss")}";
        var hash = ComputeHash(input);
        
        // 使用哈希值计算卦象编号 (1-64)
        var hexagramNumber = (Math.Abs(hash) % 64) + 1;
        return hexagramNumber;
    }

    /// <summary>
    /// 基于输入计算动爻 (1-6)
    /// </summary>
    public int ComputeChangingLine(string query, DateTime? time = null)
    {
        var input = $"line:{query}:{time?.ToString("yyyyMMddHHmmss") ?? DateTime.Now.ToString("yyyyMMddHHmmss")}";
        var hash = ComputeHash(input);
        
        // 动爻 1-6
        return (Math.Abs(hash) % 6) + 1;
    }

    /// <summary>
    /// 基于输入计算六爻 (每爻 6-9)
    /// </summary>
    public int[] ComputeSixLines(string query, DateTime? time = null)
    {
        var lines = new int[6];
        var baseTime = time ?? DateTime.Now;
        
        for (int i = 0; i < 6; i++)
        {
            // 每爻使用不同的输入计算
            var input = $"yao{i}:{query}:{baseTime.AddSeconds(i).ToString("yyyyMMddHHmmssfff")}";
            var hash = ComputeHash(input);
            
            // 易经爻值: 6(老阴), 7(少阳), 8(少阴), 9(老阳)
            // 使用哈希值映射到 6-9
            var lineValue = (Math.Abs(hash) % 4) + 6;
            lines[i] = lineValue;
        }
        
        return lines;
    }

    /// <summary>
    /// 基于输入计算塔罗牌 (0-21 大阿尔卡纳)
    /// </summary>
    public int ComputeTarotCard(string query, DateTime? time = null, int position = 0)
    {
        var input = $"tarot{position}:{query}:{time?.ToString("yyyyMMddHHmmss") ?? DateTime.Now.ToString("yyyyMMddHHmmss")}";
        var hash = ComputeHash(input);
        
        // 大阿尔卡纳 0-21
        return Math.Abs(hash) % 22;
    }

    /// <summary>
    /// 基于输入计算塔罗牌正逆位
    /// </summary>
    public bool ComputeTarotUpright(string query, DateTime? time = null, int position = 0)
    {
        var input = $"upright{position}:{query}:{time?.ToString("yyyyMMddHHmmss") ?? DateTime.Now.ToString("yyyyMMddHHmmss")}";
        var hash = ComputeHash(input);
        
        // 偶数为正位，奇数为逆位
        return hash % 2 == 0;
    }

    /// <summary>
    /// 基于输入计算星座运势指数 (0-100)
    /// </summary>
    public int ComputeFortuneScore(string zodiacName, string aspect, DateTime date)
    {
        var input = $"{zodiacName}:{aspect}:{date:yyyyMMdd}";
        var hash = ComputeHash(input);
        
        // 运势分数 0-100
        return Math.Abs(hash) % 101;
    }

    /// <summary>
    /// 基于输入计算幸运数字
    /// </summary>
    public int[] ComputeLuckyNumbers(string query, DateTime? time = null, int count = 3)
    {
        var numbers = new HashSet<int>();
        var baseTime = time ?? DateTime.Now;
        int attempt = 0;
        
        while (numbers.Count < count && attempt < 100)
        {
            var input = $"lucky{attempt}:{query}:{baseTime.AddTicks(attempt).Ticks}";
            var hash = ComputeHash(input);
            var number = (Math.Abs(hash) % 99) + 1; // 1-99
            numbers.Add(number);
            attempt++;
        }
        
        return numbers.ToArray();
    }

    /// <summary>
    /// 基于输入计算幸运颜色
    /// </summary>
    public string ComputeLuckyColor(string query, DateTime? time = null)
    {
        var colors = new[] { "红色", "橙色", "黄色", "绿色", "青色", "蓝色", "紫色", "粉色", "白色", "黑色", "金色", "银色" };
        var input = $"color:{query}:{time?.ToString("yyyyMMddHHmmss") ?? DateTime.Now.ToString("yyyyMMddHHmmss")}";
        var hash = ComputeHash(input);
        
        return colors[Math.Abs(hash) % colors.Length];
    }

    /// <summary>
    /// 基于输入计算幸运方位
    /// </summary>
    public string ComputeLuckyDirection(string query, DateTime? time = null)
    {
        var directions = new[] { "东", "南", "西", "北", "东南", "东北", "西南", "西北" };
        var input = $"direction:{query}:{time?.ToString("yyyyMMddHHmmss") ?? DateTime.Now.ToString("yyyyMMddHHmmss")}";
        var hash = ComputeHash(input);
        
        return directions[Math.Abs(hash) % directions.Length];
    }

    /// <summary>
    /// 基于输入计算八字五行强度
    /// </summary>
    public Dictionary<string, int> ComputeFiveElementsStrength(string bazi, DateTime? time = null)
    {
        var elements = new[] { "金", "木", "水", "火", "土" };
        var strengths = new Dictionary<string, int>();
        var baseTime = time ?? DateTime.Now;
        
        for (int i = 0; i < elements.Length; i++)
        {
            var input = $"wuxing{i}:{bazi}:{elements[i]}:{baseTime.ToString("yyyyMMddHHmmss")}";
            var hash = ComputeHash(input);
            strengths[elements[i]] = Math.Abs(hash) % 101; // 0-100
        }
        
        return strengths;
    }

    /// <summary>
    /// 基于输入计算紫微斗数宫位
    /// </summary>
    public int ComputeZiWeiPalace(string birthData, string palaceName)
    {
        var input = $"ziwei:{birthData}:{palaceName}";
        var hash = ComputeHash(input);
        
        // 紫微斗数十二宫位
        return (Math.Abs(hash) % 12) + 1;
    }

    /// <summary>
    /// 基于输入计算星盘相位角度
    /// </summary>
    public double ComputeAstrologyAspect(string planet1, string planet2, DateTime time)
    {
        var input = $"aspect:{planet1}:{planet2}:{time:yyyyMMddHHmmss}";
        var hash = ComputeHash(input);
        
        // 返回 0-360 度的角度
        return Math.Abs(hash) % 360;
    }

    /// <summary>
    /// 计算综合运势指数
    /// </summary>
    public double ComputeOverallFortuneIndex(string userId, DateTime date)
    {
        var input = $"fortune:{userId}:{date:yyyyMMdd}";
        var hash = ComputeHash(input);
        
        // 返回 0.0 - 100.0 的运势指数
        return Math.Abs(hash) % 1000 / 10.0;
    }

    /// <summary>
    /// 使用 SHA256 计算字符串哈希值
    /// </summary>
    private int ComputeHash(string input)
    {
        using var sha256 = SHA256.Create();
        var bytes = Encoding.UTF8.GetBytes(input);
        var hash = sha256.ComputeHash(bytes);
        
        // 取前4字节转换为整数
        return BitConverter.ToInt32(hash, 0);
    }
}
