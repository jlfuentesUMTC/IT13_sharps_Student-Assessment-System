# Statistics Specification

Baseline: a971b88. Implementation: App.BLL/Analysis, App.BLL/Strategies and App.BLL/Managers.

## Item analysis
- Difficulty P = correct response count / item response count; zero denominator returns 0. Easy > 0.75; Difficult < 0.25; otherwise Average. Classification uses unrounded P.
- Rank distinct students by sum of PointsEarned descending, then StudentId ascending. Group size n = max(1, round(N * 0.27, AwayFromZero)) for N > 0; otherwise 0. Upper and lower groups are the first and last n students. For N=1 groups overlap.
- Discrimination D = upper correct / n - lower correct / n; zero group size returns 0. Interpret and flag after rounding D to three decimals (default .NET midpoint rounding).

| Rounded D | Interpretation | Flag |
|---|---|---|
| >= 0.40 | Very Good | None |
| >= 0.30 and < 0.40 | Good | None |
| >= 0.20 and < 0.30 | Marginal | Revise |
| < 0.20 | Poor | Discard |

AnalysisSettings supplies the default thresholds. Reliability is N >= 30; smaller samples are not suppressed but must be interpreted cautiously. Empty input returns an empty ItemAnalysisResult. Choice analysis counts each choice overall and in both groups; unanswered responses do not count toward a choice. The algorithm assumes one response per student per item in the selected assessment population; repeated attempts may distort counts.

## Class performance
Input is the saved percentage for each result returned for the selected test and optional section.
- Mean = sum / N. Median = middle sorted value, or average of the two middle values.
- Mode = all most frequent values in ascending order; empty if all occur once or input is empty.
- Population standard deviation = sqrt(sum((x - mean)^2) / N), not sample standard deviation.
- Percentile rank = 100 * (count below + 0.5 * count equal) / N.
- Percentile value uses nearest rank: sort ascending and take ceil(p*N/100), clamped to 1..N. Report rows: 90, 75, 50, 25, 10. The 50th nearest-rank value may differ from the arithmetic median for even N despite its UI label.
- Empty numeric inputs return 0; empty modes return an empty list.
- Histogram bins: [0,50), [50,60), [60,70), [70,75), [75,80), [80,85), [85,90), [90,100.0001). Out-of-range values are ignored.
- Top performers: first five by percentage descending. Intervention: below passing percentage (default 75), ascending. Weakest topic uses earned/possible points for complete, nonduplicated response sets; ties by topic name.

## Scoring
Each question earns its assigned points if correct, otherwise zero (including unanswered). Raw score is the sum of earned points; total is sum of assigned points. Percentage = round(raw / total * 100, 2), or 0 for nonpositive total. Pass if rounded percentage >= passing threshold. Default grade thresholds: A >=90, B >=85, C >=80, D >=75, F otherwise. GradeScale rounds to two decimals and selects the first descending minimum threshold. MaxPercent is metadata, not a separate comparison. Save result and answers through IAttemptRepository.SaveAttempt.

## Verification
Example: 4/5 = 80%, C, passed at 75%; P=4/5=0.8 (Easy); upper correct 3, lower correct 1, n=4 gives D=0.5 (Very Good). For [70,90], mean and median 80, population SD 10, nearest-rank P50=70. See phase 4 StatisticalVerification.md and FinalIntegrationVerification.md for existing evidence. No new execution was performed for this documentation review.
