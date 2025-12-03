namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7518 = Foo of Foo7517 | Bar

[<RequireQualifiedAccess>]
module Foo7518 =
    let foo: Foo7518 = Foo7518.Foo Foo7517.foo
