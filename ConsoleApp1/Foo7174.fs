namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7174 = Foo of Foo7173 | Bar

[<RequireQualifiedAccess>]
module Foo7174 =
    let foo: Foo7174 = Foo7174.Foo Foo7173.foo
