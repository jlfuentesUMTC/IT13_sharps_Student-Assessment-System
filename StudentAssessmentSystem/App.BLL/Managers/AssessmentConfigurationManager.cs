using System;
using System.Collections.Generic;
using System.Linq;
using App.BLL.Analysis;
using App.BLL.Strategies;
using App.DAL.Interfaces;
using App.Models.Academic;

namespace App.BLL.Managers
{
    // Manage assessment configuration operations.
    public class AssessmentConfigurationManager
    {
        // Keep the required values and services.
        private readonly IConfigurationRepository repository;

        // Set up the assessment configuration manager.
        public AssessmentConfigurationManager(IConfigurationRepository repository)
        {
            this.repository = repository;
        }

        // Get grade scale.
        public List<GradeScaleRecord> GetGradeScale()
        {
            return repository.GetGradeScale();
        }

        // Get settings.
        public AssessmentRuleSettings GetSettings()
        {
            return repository.GetSettings();
        }

        // Save grade scale.
        public void SaveGradeScale(IList<GradeScaleRecord> ranges)
        {
            if (ranges == null || ranges.Count < 2)
                throw new InvalidOperationException("Provide at least two grade ranges.");
            List<GradeScaleRecord> ordered = ranges.OrderByDescending(r => r.MinPercent).ToList();
            // Process each range.
            foreach (GradeScaleRecord range in ordered)
            {
                // Check for missing input.
                if (string.IsNullOrWhiteSpace(range.Letter))
                    throw new InvalidOperationException("Every grade range needs a letter.");
                if (range.MinPercent < 0 || range.MaxPercent > 100 || range.MinPercent > range.MaxPercent)
                    throw new InvalidOperationException("Grade percentages must form valid ranges from 0 to 100.");
            }
            if (Math.Abs(ordered[0].MaxPercent - 100) > 0.01 || Math.Abs(ordered[ordered.Count - 1].MinPercent) > 0.01)
                throw new InvalidOperationException("The grading scale must cover 0 through 100 percent.");
            // Process the items in order.
            for (int i = 0; i < ordered.Count - 1; i++)
                if (ordered[i + 1].MaxPercent >= ordered[i].MinPercent)
                    throw new InvalidOperationException("Grade ranges cannot overlap.");
            repository.SaveGradeScale(ordered);
        }

        // Save settings.
        public void SaveSettings(AssessmentRuleSettings settings)
        {
            // Handle a missing settings.
            if (settings == null)
                throw new ArgumentNullException("settings");
            if (settings.PassingScore < 1 || settings.PassingScore > 100)
                throw new InvalidOperationException("Passing score must be from 1 to 100.");
            if (settings.GroupFraction <= 0 || settings.GroupFraction > 0.50)
                throw new InvalidOperationException("Upper/lower group must be greater than 0 and at most 50%.");
            if (settings.MinResponses < 1)
                throw new InvalidOperationException("Minimum responses must be at least 1.");
            if (settings.DifficultBelow < 0 || settings.EasyAbove > 1 || settings.DifficultBelow >= settings.EasyAbove)
                throw new InvalidOperationException("Difficulty cutoffs must be between 0 and 1, with difficult below easy.");
            if (!(settings.VeryGoodFrom > settings.GoodFrom && settings.GoodFrom > settings.MarginalFrom && settings.MarginalFrom >= 0))
                throw new InvalidOperationException("Discrimination thresholds must descend from Very Good to Marginal.");
            repository.SaveSettings(settings);
        }

        // Build grade scale.
        public GradeScale BuildGradeScale()
        {
            List<GradeScaleRecord> records = GetGradeScale();
            return records.Count == 0 ? GradeScale.Default() : new GradeScale(records.Select(r => new GradeRange
            { Letter = r.Letter, MinPercent = r.MinPercent, MaxPercent = r.MaxPercent }));
        }

        // Build analysis settings.
        public AnalysisSettings BuildAnalysisSettings()
        {
            AssessmentRuleSettings s = GetSettings();
            return new AnalysisSettings
            {
                GroupFraction = s.GroupFraction,
                MinResponses = s.MinResponses,
                EasyAbove = s.EasyAbove,
                DifficultBelow = s.DifficultBelow,
                VeryGoodFrom = s.VeryGoodFrom,
                GoodFrom = s.GoodFrom,
                MarginalFrom = s.MarginalFrom
            };
        }
    }
}
