using System.Collections.Generic;
using App.Models.Academic;

namespace App.DAL.Interfaces
{
    public interface IConfigurationRepository
    {
        List<GradeScaleRecord> GetGradeScale();
        AssessmentRuleSettings GetSettings();
        void SaveGradeScale(IList<GradeScaleRecord> ranges);
        void SaveSettings(AssessmentRuleSettings settings);
    }
}
