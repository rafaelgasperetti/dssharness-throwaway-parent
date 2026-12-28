Answer with exactly this plan of one work item, and look nothing up:

- name: clamp-upper-limit
- title: Keep a number at its upper limit
- instructions: In libs/inner/src/Limits.cs, Clamp answers the lower limit for a number above the upper one. Make it answer the upper one. Change nothing else.
- ownedPaths: libs/inner/src/**
- forbiddenPaths: tests/**
- reuses: one entry, path libs/inner/src/Limits.cs, what "Clamp, which it mends"
- creates, replaces: two empty lists, [] each. Write no words into them.
- tests: Throwaway.Tests.LimitsTests
- newTests: none
- noClass: The change decides nothing that is decided anywhere else.
- done: A number above the upper limit is kept at it, and the tests are green.
