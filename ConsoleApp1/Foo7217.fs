namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7217 = Foo of Foo7216 | Bar

[<RequireQualifiedAccess>]
module Foo7217 =
    let foo: Foo7217 = Foo7217.Foo Foo7216.foo
