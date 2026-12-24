using System.Collections.Generic;

namespace GGO
{
    /// <summary>V0.5 阶段1：可配置比赛规则校验。当前引擎支持 2 半场；加时/点球仅保留配置位并明确标记未实现。</summary>
    public static class GGOMatchRules
    {
        public const int SupportedHalfCount = 2;
        public static string Validate(GGOMatchConfig c)
        {
            if (c == null) return "规则配置为空";
            var warnings = new List<string>();
            if (c.halfCount != SupportedHalfCount) warnings.Add($"halfCount={c.halfCount} 暂不支持（当前仅支持 {SupportedHalfCount} 半场）");
            if (c.allowExtraTime) warnings.Add("加时赛规则位已保留，但当前引擎未实现加时赛");
            if (c.allowPenaltyShootout) warnings.Add("点球大战规则位已保留，但当前引擎未实现点球大战");
            if (c.maxSubstitutions < 0) warnings.Add("maxSubstitutions 不能为负");
            if (c.goalRestartMs < 0f || c.freeKickMs < 0f) warnings.Add("死球恢复时间不能为负");
            return warnings.Count == 0 ? null : string.Join("；", warnings);
        }
    }
}
