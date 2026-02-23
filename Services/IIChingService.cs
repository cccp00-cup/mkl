using DivinationSharp.Models;

namespace DivinationSharp.Services;

/// <summary>
/// 易经服务接口
/// </summary>
public interface IIChingService
{
    /// <summary>
    /// 投掷铜钱获取卦象
    /// </summary>
    /// <returns>卦象</returns>
    IChingHexagram CastHexagram();

    /// <summary>
    /// 根据序号获取卦象
    /// </summary>
    /// <param name="number">卦序号（1-64）</param>
    /// <returns>卦象</returns>
    IChingHexagram GetHexagram(int number);

    /// <summary>
    /// 获取卦象解读
    /// </summary>
    /// <param name="hexagram">卦象</param>
    /// <returns>解读</returns>
    string GetInterpretation(IChingHexagram hexagram);

    /// <summary>
    /// 获取变卦
    /// </summary>
    /// <param name="hexagram">原卦</param>
    /// <returns>变卦</returns>
    IChingHexagram GetChangingHexagram(IChingHexagram hexagram);

    /// <summary>
    /// 获取所有六十四卦
    /// </summary>
    /// <returns>卦象列表</returns>
    List<IChingHexagram> GetAllHexagrams();
}
