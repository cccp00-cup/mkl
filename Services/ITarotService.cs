using DivinationSharp.Models;

namespace DivinationSharp.Services;

/// <summary>
/// 塔罗牌服务接口
/// </summary>
public interface ITarotService
{
    /// <summary>
    /// 抽取单张牌
    /// </summary>
    /// <returns>塔罗牌</returns>
    TarotCard DrawCard();

    /// <summary>
    /// 抽取多张牌
    /// </summary>
    /// <param name="count">牌数</param>
    /// <returns>塔罗牌数组</returns>
    TarotCard[] DrawCards(int count);

    /// <summary>
    /// 获取牌阵解读
    /// </summary>
    /// <param name="cards">塔罗牌数组</param>
    /// <param name="spreadType">牌阵类型</param>
    /// <returns>解读结果</returns>
    string GetSpreadReading(TarotCard[] cards, string spreadType = "通用");

    /// <summary>
    /// 获取爱情解读
    /// </summary>
    /// <param name="card">塔罗牌</param>
    /// <returns>爱情解读</returns>
    string GetLoveReading(TarotCard card);

    /// <summary>
    /// 获取事业解读
    /// </summary>
    /// <param name="card">塔罗牌</param>
    /// <returns>事业解读</returns>
    string GetCareerReading(TarotCard card);

    /// <summary>
    /// 获取财富解读
    /// </summary>
    /// <param name="card">塔罗牌</param>
    /// <returns>财富解读</returns>
    string GetWealthReading(TarotCard card);

    /// <summary>
    /// 获取健康解读
    /// </summary>
    /// <param name="card">塔罗牌</param>
    /// <returns>健康解读</returns>
    string GetHealthReading(TarotCard card);

    /// <summary>
    /// 获取所有大阿尔卡纳牌
    /// </summary>
    /// <returns>塔罗牌列表</returns>
    List<TarotCard> GetAllCards();

    /// <summary>
    /// 获取可用牌阵列表
    /// </summary>
    /// <returns>牌阵名称数组</returns>
    string[] GetAvailableSpreads();
}
