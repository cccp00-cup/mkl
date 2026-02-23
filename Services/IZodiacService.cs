using DivinationSharp.Models;

namespace DivinationSharp.Services;

/// <summary>
/// 星座服务接口
/// </summary>
public interface IZodiacService
{
    /// <summary>
    /// 根据日期获取星座
    /// </summary>
    /// <param name="date">日期</param>
    /// <returns>星座信息</returns>
    ZodiacSign GetZodiacSign(DateTime date);

    /// <summary>
    /// 获取今日运势
    /// </summary>
    /// <param name="zodiacSign">星座</param>
    /// <returns>今日运势</returns>
    string GetDailyFortune(ZodiacSign zodiacSign);

    /// <summary>
    /// 获取爱情运势
    /// </summary>
    /// <param name="zodiacSign">星座</param>
    /// <returns>爱情运势</returns>
    string GetLoveFortune(ZodiacSign zodiacSign);

    /// <summary>
    /// 获取事业运势
    /// </summary>
    /// <param name="zodiacSign">星座</param>
    /// <returns>事业运势</returns>
    string GetCareerFortune(ZodiacSign zodiacSign);

    /// <summary>
    /// 获取所有星座
    /// </summary>
    /// <returns>星座列表</returns>
    List<ZodiacSign> GetAllZodiacSigns();
}
