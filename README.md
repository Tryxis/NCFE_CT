# NCFE Code Test - LearnerService refactor

## Changes

- Added interfaces for the archive, the learner stores, the failover repository, the settings and the failover policy.
- Added adapters around the three restricted classes so they could sit behind interfaces without being changed. `FailoverLearnerDataAccess` is static, so it needed one regardless.
- `FailoverRepository` implements `IFailoverRepository` directly, as it wasn't restricted.
- Moved the failover check out of `GetLearner` into `FailoverPolicy`. `LearnerService` just asks if failover is on.
- Moved the 100 / 10 minute values and the config read into `FailoverSettings`, so they're named rather than buried in the method.
- The current time gets passed into `FailoverPolicy` instead of it calling `DateTime.Now`, so the 10 minute boundary can actually be tested.
- `LearnerService` takes everything through its constructor. Both stores are `ILearnerDataAccess`, so picking one is a single line and the archive lookup isn't repeated.
- Kept a parameterless constructor so `new LearnerService()` still works, since there's no DI container in this project. I'd remove it if there was one.
- Removed unused usings.

## Behaviour changes

- `IsFailoverModeEnabled` uses `bool.TryParse` now, so `TRUE` works as well as `true`/`True`. Missing or invalid means off.
- A null response from a store throws `InvalidOperationException` (used to be a `NullReferenceException` and crashed).
- A response with no learner also throws - it used to return null. I changed this because it's ambiguous as to wether the response meant "no user" or something went wrong. 
- The failover repository returning null counts as no failures.

## Tests

16 tests in `Ncfe.CodeTest.Tests` using xUnit and Moq. 

They cover every route through `GetLearner`, 100 vs 101 failures bounds behaviour, the 10 minute window, the on/off setting and the null cases.


## Not done / would do next / out of scope

- Upgraded to .NET8+. Would have allowed for a proper DI container and nullable model properties.
- Logging - failover switching on and off, the repository failing, missing config. Would have used `ILogger` but didn't want to introduce a package dependency to the test.
- A failed call to the main store isn't handled, the exception just goes back up. Could retry, or fall back to the failover store for that request.
- Nothing writes failover entries, so that has to happen somewhere else or failover never kicks in.
- Filter entries by date in the database instead of loading all of them, and skip it entirely when failover is switched off.
- Make sure entry timestamps are stored as UTC, since the window is compared in UTC.
- Null checks on constructor arguments.
- Threshold and window into config.
- DI container in the host app, and async if the data sources support it.

I left `Learner` and `LearnerResponse` in the root namespace even though they're in the `Models` folder. Moving them would change the return types of the restricted classes. 
