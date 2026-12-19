using System.Collections.Generic;
using App.Models.Academic;

namespace App.DAL.Interfaces
{
    // Define the configuration repository operations.
    public interface IConfigurationRepository
    {
        // Get grade scale.
        List<GradeScaleRecord> GetGradeScale();
        // Get settings.
        AssessmentRuleSettings GetSettings();
        // Save grade scale.
        void SaveGradeScale(IList<GradeScaleRecord> ranges);
        // Save settings.
        void SaveSettings(AssessmentRuleSettings settings);
    }
}
