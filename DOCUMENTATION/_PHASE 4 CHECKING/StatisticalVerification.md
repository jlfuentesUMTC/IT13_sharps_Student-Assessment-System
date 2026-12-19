# Statistical Verification Report

## 1. Project Information

| Property | Details |
|---|---|
| Project | Student Assessment System with Item Analysis |
| Course | IT 13 |
| Verification Date | December 13, 2026 |
| Verified By | Qian Jedmarr Forro |
| Database | AssessmentDB |
| Database Server | Microsoft SQL Server 2022 RTM-CU28 |
| Application | C# Windows Forms |
| Verification Method | SQL Server and application output comparison |
| Overall Result | PASSED |

## 2. Verification Objectives

- Verify the accuracy of the Difficulty Index (P).
- Verify the accuracy of the Discrimination Index (D).
- Verify difficulty classifications.
- Verify discrimination interpretations.
- Verify item recommendations.
- Verify insufficient sample size warnings.
- Verify live assessment submission and score persistence.

## 3. Testing Environment

| Component | Configuration |
|---|---|
| Framework | .NET Framework 4.8 |
| Language | C# 7.3 |
| IDE | Visual Studio 2022 |
| Database Management | SQL Server Management Studio |
| Database Hosting | Somee |
| Verification Script | database/03_checks.sql |
| Assessment | Midterm Exam - C# Fundamentals |
| Selected Sections | All Sections |
| Total Respondents | 60 |
| Total Questions | 20 |
| Upper Group | 16 |
| Lower Group | 16 |

## 4. Statistical Formulas

### Difficulty Index

P = Correct Responses / Total Responses

| Value | Classification |
|---|---|
| P > 0.75 | Easy |
| 0.25 <= P <= 0.75 | Average |
| P < 0.25 | Difficult |

### Discrimination Index

D = (Upper Correct / Group Size) - (Lower Correct / Group Size)

The upper and lower groups consist of approximately 27%
of the respondents ranked by assessment score.

| Value | Interpretation | Recommendation |
|---|---|---|
| D >= 0.40 | Very Good | Retain |
| 0.30 <= D < 0.40 | Good | Retain |
| 0.20 <= D < 0.30 | Marginal | Revise |
| D < 0.20 | Poor | Discard |

## 5. Complete SQL and Application Comparison

| Item | SQL P | App P | SQL D | App D | Difficulty | Interpretation | Recommendation | Result |
|---|---|---|---|---|---|---|---|---|
| 1 | 0.867 | 0.87 | -0.063 | -0.063 | Easy | Poor | Discard | PASS |
| 2 | 0.850 | 0.85 | 0.500 | 0.500 | Easy | Very Good | Retain | PASS |
| 3 | 0.583 | 0.58 | 0.688 | 0.688 | Average | Very Good | Retain | PASS |
| 4 | 0.600 | 0.60 | -0.125 | -0.125 | Average | Poor | Discard | PASS |
| 5 | 0.917 | 0.92 | 0.188 | 0.188 | Easy | Poor | Discard | PASS |
| 6 | 0.700 | 0.70 | -0.313 | -0.313 | Average | Poor | Discard | PASS |
| 7 | 0.917 | 0.92 | 0.063 | 0.063 | Easy | Poor | Discard | PASS |
| 8 | 0.567 | 0.57 | 1.000 | 1.000 | Average | Very Good | Retain | PASS |
| 9 | 0.950 | 0.95 | 0.000 | 0.000 | Easy | Poor | Discard | PASS |
| 10 | 0.800 | 0.80 | 0.313 | 0.313 | Easy | Good | Retain | PASS |
| 11 | 0.533 | 0.53 | 0.438 | 0.438 | Average | Very Good | Retain | PASS |
| 12 | 0.250 | 0.25 | 0.125 | 0.125 | Average | Poor | Discard | PASS |
| 13 | 0.883 | 0.88 | 0.063 | 0.063 | Easy | Poor | Discard | PASS |
| 14 | 0.500 | 0.50 | 1.000 | 1.000 | Average | Very Good | Retain | PASS |
| 15 | 0.600 | 0.60 | 0.438 | 0.438 | Average | Very Good | Retain | PASS |
| 16 | 0.783 | 0.78 | 0.500 | 0.500 | Easy | Very Good | Retain | PASS |
| 17 | 0.833 | 0.83 | 0.563 | 0.563 | Easy | Very Good | Retain | PASS |
| 18 | 0.533 | 0.53 | -0.438 | -0.438 | Average | Poor | Discard | PASS |
| 19 | 0.883 | 0.88 | 0.188 | 0.188 | Easy | Poor | Discard | PASS |
| 20 | 0.567 | 0.57 | 0.813 | 0.813 | Average | Very Good | Retain | PASS |

SQL displays the difficulty index to three decimal places,
while the application displays it to two decimal places.

The differences are expected display rounding differences.

A dash in the Flag column represents an item without
a revision or discard recommendation.

## 6. Statistical Summary

### Difficulty Distribution

| Classification | Count | Percentage |
|---|---|---|
| Easy | 10 | 50% |
| Average | 10 | 50% |
| Difficult | 0 | 0% |
| Total | 20 | 100% |

### Discrimination Distribution

| Interpretation | Count | Percentage |
|---|---|---|
| Very Good | 9 | 45% |
| Good | 1 | 5% |
| Marginal | 0 | 0% |
| Poor | 10 | 50% |
| Total | 20 | 100% |

### Item Recommendations

| Recommendation | Count |
|---|---|
| Retain | 10 |
| Revise | 0 |
| Discard | 10 |

## 7. Sample Size Verification

| Section | Respondents | Upper Group | Lower Group | Expected Warning | Actual Warning | Result |
|---|---|---|---|---|---|---|
| BSIT 1-A | 36 | 10 | 10 | Hidden | Hidden | PASS |
| BSIT 1-B | 24 | 6 | 6 | Visible | Visible | PASS |
| All Sections | 60 | 16 | 16 | Hidden | Hidden | PASS |

The application correctly displays an insufficient sample
size warning when the number of respondents is below 30.

## 8. Observed Statistical Conditions

| Condition | Evidence | Result |
|---|---|---|
| Negative discrimination | Items 1, 4, 6 and 18 | PASS |
| Perfect positive discrimination | Items 8 and 14 | PASS |
| Zero discrimination | Item 9 | PASS |
| Difficulty boundary of 0.25 | Item 12 classified as Average | PASS |
| Poor discrimination recommendation | 10 items flagged Discard | PASS |
| Acceptable discrimination | 10 items without flags | PASS |

## 9. Live Assessment Verification

| Property | Verified Value |
|---|---|
| Assessment | Quiz - Live Demo |
| Test ID | 2 |
| Instance ID | 3 |
| Section | BSIT 1-A |
| Duration | 15 minutes |
| Questions | 5 |
| Total Points | 5 |
| Passing Percentage | 75% |
| Result ID | 61 |
| Correct Answers | 4 |
| Incorrect Answers | 1 |
| Unanswered Questions | 0 |
| Raw Score | 4.00 |
| Percentage | 80.00% |
| Letter Grade | C |
| Result | Passed |
| Saved Answer Records | 5 |
| Score Consistency | MATCH |

### Answer Verification

| Item | Selected Answer | Correctness | Points |
|---|---|---|---|
| 1 | var | Correct | 1.00 |
| 2 | 3 | Correct | 1.00 |
| 3 | decimal | Correct | 1.00 |
| 4 | Throws FormatException | Correct | 1.00 |
| 5 | exit | Incorrect | 0.00 |
| Total | | | 4.00 |

The saved raw score matches the sum of points earned
from the five persisted student answer records.

## 10. Database Record Verification

| Table | Expected | Actual | Result |
|---|---|---|---|
| Users | 63 | 63 | PASS |
| Students | 60 | 60 | PASS |
| Teachers | 2 | 2 | PASS |
| Questions | 20 | 20 | PASS |
| QuestionChoices | 80 | 80 | PASS |
| Tests | 2 | 2 | PASS |
| TestInstances | 3 | 3 | PASS |
| TestResults | 61 | 61 | PASS |
| StudentAnswers | 1205 | 1205 | PASS |

## 11. Statistical Comparison Results

| Verification Criteria | Passed | Failed |
|---|---|---|
| Difficulty Index | 20 | 0 |
| Discrimination Index | 20 | 0 |
| Difficulty Classification | 20 | 0 |
| Discrimination Interpretation | 20 | 0 |
| Item Recommendation | 20 | 0 |
| Total | 100 | 0 |

Statistical comparison pass rate: 100%.

This percentage applies only to the 100 displayed
statistical comparisons performed on the selected dataset.

## 12. Screenshot Evidence

### SQL Statistical Results

![SQL Statistical Results](Evidence/01_SQL_Statistics.png)

### Application Items 1 to 7

![Application Items 1 to 7](Evidence/02_App_Items_01_07.png)

### Application Items 8 to 14

![Application Items 8 to 14](Evidence/03_App_Items_08_14.png)

### Application Items 14 to 20

![Application Items 14 to 20](Evidence/04_App_Items_14_20.png)

### Insufficient Sample Size Warning

![Insufficient Sample Warning](Evidence/05_Insufficient_Sample.png)

### Sufficient Sample Size

![Sufficient Sample](Evidence/06_Sufficient_Sample.png)

### Live Quiz Submission

![Live Quiz Submission](Evidence/07_Live_Quiz_Result.png)

### Database Score Verification

![Database Score Verification](Evidence/08_Database_Score_Check.png)

## 13. Limitations and Remaining Verification

- The comparison covers one seeded 20-item examination.
- The live assessment verification covers one submission.
- No marginal discrimination items occurred in the selected dataset.
- No difficult items occurred in the combined-section analysis.
- Additional statistical edge cases require automated testing.
- Fresh database seed execution remains pending.
- Database backup and restoration remain pending.
- Final application build and NUnit execution remain pending.
- Screenshot files must be added to the Evidence directory.

## 14. Conclusion

The Student Assessment System successfully demonstrated
consistent difficulty and discrimination calculations
between SQL Server and the C# application.

All 20 assessment items matched the SQL reference results
at the displayed precision, including their classifications,
interpretations, and recommendations.

The application also correctly handled insufficient sample
size warnings and successfully persisted a live assessment
submission with consistent scoring.

The statistical comparison is considered passed for the
tested dataset. Final integration acceptance remains subject
to the remaining database and automated testing activities.
