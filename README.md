# Learner Service Refactor
The code test wanted a refactor of `LearnerServices.GetLearner`, a refactor that would make it more maintainable, make it comply with SOLID principles and make it easier to test.

## Initial Implementation Problems
The initial implementation had a few noticeable problems, the most obvious one when I first looked was it would be near impossible to test with how it had constructed its dependencies. 
Instead of using Dependency Injection to establish what it depends on and how it would use them it instead constructs its dependencies in its method. This is incredibly difficult to test as you're completely reliant on the behaviours of other services in your tests which can make it harder to pin down why a test may be failing - even more so if that dependent is a low SLA 3rd party service.

There was also the problem of it not following the SOLID principles, it had too many responsibilities, it wasn't open to (easy) expansion due to its branching behaviours and it didn't follow Dependency Inversion Principles.

## Approach
For my approach I figured it would be best to make the `LearnerService` into more of an orchestrator, it would call what it needed to make the best decisions instead of having those decisions within its own code. This slimmed down the class, gave it a Single Responsibility and allowed us to pull out and test individual paths with ease.

I also wanted to make Interfaces for the class I was allowed to touch, so the non-legacy classes. And for the legacy classes that I couldn't touch as much I went with making an Adaptor as it gave me more control over the code within testing without potentially impacting the "legacy code" itself. I obviously would have preferred a direct interface setup but this is a good pattern when changes are high risk or impossible (3rd party etc.).

I made the settings into a Concrete Object that we could build and use via Dependency Injection, currently it only works as a Snapshot of what the Config would've looked like on the applications start. In a real life environment I would've gone with some kind of Options Monitor.


##Testing
Unit Tests were done with xUnit and Moq, they support a lot of versions of .Net and are something I am very comfortable with using. 

