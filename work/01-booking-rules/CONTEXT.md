# Review the rule for completing a trip

This example brief illustrates how I scope a coding task with [ICM](https://github.com/AlexTechLegend/ICM-Architecture/blob/main/setup/architecture.md). It is not a recorded agent run or a benchmark.

**Task:** Verify that a trip cannot be completed before the driver records arrival at the destination.

**Inputs:** Start with [Trip.cs](../../src/Xride.Domain/Booking/Trip.cs), [FareRecord.cs](../../src/Xride.Domain/Booking/FareRecord.cs) and [TripTests.cs](../../tests/Xride.UnitTests/TripTests.cs). If the expected rule cannot be established from those files, identify what is missing before widening the search.

**Output:** Report which transition succeeds, which fails, whether either records a fare, and which tests support that conclusion. No code change is needed if the existing checks cover the rule.

**Human check:** Compare the observed behaviour with the booking rule. A green build alone is not evidence that the rule matches the intended passenger or driver experience.
