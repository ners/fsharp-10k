namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7627 = Foo of Foo7626 | Bar

[<RequireQualifiedAccess>]
module Foo7627 =
    let foo: Foo7627 = Foo7627.Foo Foo7626.foo
