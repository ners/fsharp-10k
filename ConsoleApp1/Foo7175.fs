namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7175 = Foo of Foo7174 | Bar

[<RequireQualifiedAccess>]
module Foo7175 =
    let foo: Foo7175 = Foo7175.Foo Foo7174.foo
