using DivinationSharp.Models;

namespace DivinationSharp.Services;

/// <summary>
/// 八字服务接口
/// </summary>
public interface IBaziService
{
    /// <summary>
    /// 根据出生日期计算八字
    /// </summary>
    /// <param name="birthDate">出生日期时间</param>
    /// <returns>八字信息</returns>
    BaziInfo CalculateBazi(DateTime birthDate);

    /// <summary>
    /// 获取五行分析
    /// </summary>
    /// <param name="bazi">八字信息</param>
    /// <returns>五行分析结果</returns>
    string GetFiveElementsAnalysis(BaziInfo bazi);

    /// <summary>
    /// 获取运势解读
    /// </summary>
    /// <param name="bazi">八字信息</param>
    /// <returns>运势解读</returns>
    string GetFortuneReading(BaziInfo bazi);
}
