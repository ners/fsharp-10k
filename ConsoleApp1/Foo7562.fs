namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7562 = Foo of Foo7561 | Bar

[<RequireQualifiedAccess>]
module Foo7562 =
    let foo: Foo7562 = Foo7562.Foo Foo7561.foo
