namespace DivinationSharp.Services;

/// <summary>
/// 计算型占卜服务接口 - 通过纯数学计算进行推演
/// </summary>
public interface IComputationalDivinationService
{
    /// <summary>
    /// 基于输入计算易经卦象 (1-64)
    /// </summary>
    /// <param name="query">占卜问题</param>
    /// <param name="time">时间，默认当前时间</param>
    /// <returns>卦象编号 1-64</returns>
    int ComputeIChingHexagram(string query, DateTime? time = null);

    /// <summary>
    /// 基于输入计算动爻 (1-6)
    /// </summary>
    /// <param name="query">占卜问题</param>
    /// <param name="time">时间，默认当前时间</param>
    /// <returns>动爻 1-6</returns>
    int ComputeChangingLine(string query, DateTime? time = null);

    /// <summary>
    /// 基于输入计算六爻 (每爻 6-9)
    /// </summary>
    /// <param name="query">占卜问题</param>
    /// <param name="time">时间，默认当前时间</param>
    /// <returns>六爻数组，值为 6-9</returns>
    int[] ComputeSixLines(string query, DateTime? time = null);

    /// <summary>
    /// 基于输入计算塔罗牌 (0-21 大阿尔卡纳)
    /// </summary>
    /// <param name="query">占卜问题</param>
    /// <param name="time">时间，默认当前时间</param>
    /// <param name="position">牌阵位置</param>
    /// <returns>塔罗牌编号 0-21</returns>
    int ComputeTarotCard(string query, DateTime? time = null, int position = 0);

    /// <summary>
    /// 基于输入计算塔罗牌正逆位
    /// </summary>
    /// <param name="query">占卜问题</param>
    /// <param name="time">时间，默认当前时间</param>
    /// <param name="position">牌阵位置</param>
    /// <returns>true为正位，false为逆位</returns>
    bool ComputeTarotUpright(string query, DateTime? time = null, int position = 0);

    /// <summary>
    /// 基于输入计算星座运势指数 (0-100)
    /// </summary>
    /// <param name="zodiacName">星座名称</param>
    /// <param name="aspect">运势方面</param>
    /// <param name="date">日期</param>
    /// <returns>运势分数 0-100</returns>
    int ComputeFortuneScore(string zodiacName, string aspect, DateTime date);

    /// <summary>
    /// 基于输入计算幸运数字
    /// </summary>
    /// <param name="query">占卜问题</param>
    /// <param name="time">时间，默认当前时间</param>
    /// <param name="count">数字个数</param>
    /// <returns>幸运数字数组</returns>
    int[] ComputeLuckyNumbers(string query, DateTime? time = null, int count = 3);

    /// <summary>
    /// 基于输入计算幸运颜色
    /// </summary>
    /// <param name="query">占卜问题</param>
    /// <param name="time">时间，默认当前时间</param>
    /// <returns>幸运颜色</returns>
    string ComputeLuckyColor(string query, DateTime? time = null);

    /// <summary>
    /// 基于输入计算幸运方位
    /// </summary>
    /// <param name="query">占卜问题</param>
    /// <param name="time">时间，默认当前时间</param>
    /// <returns>幸运方位</returns>
    string ComputeLuckyDirection(string query, DateTime? time = null);

    /// <summary>
    /// 基于输入计算八字五行强度
    /// </summary>
    /// <param name="bazi">八字</param>
    /// <param name="time">时间，默认当前时间</param>
    /// <returns>五行强度字典</returns>
    Dictionary<string, int> ComputeFiveElementsStrength(string bazi, DateTime? time = null);

    /// <summary>
    /// 基于输入计算紫微斗数宫位
    /// </summary>
    /// <param name="birthData">出生数据</param>
    /// <param name="palaceName">宫位名称</param>
    /// <returns>宫位编号 1-12</returns>
    int ComputeZiWeiPalace(string birthData, string palaceName);

    /// <summary>
    /// 基于输入计算星盘相位角度
    /// </summary>
    /// <param name="planet1">行星1</param>
    /// <param name="planet2">行星2</param>
    /// <param name="time">时间</param>
    /// <returns>相位角度 0-360</returns>
    double ComputeAstrologyAspect(string planet1, string planet2, DateTime time);

    /// <summary>
    /// 计算综合运势指数
    /// </summary>
    /// <param name="userId">用户标识</param>
    /// <param name="date">日期</param>
    /// <returns>运势指数 0.0-100.0</returns>
    double ComputeOverallFortuneIndex(string userId, DateTime date);
}
