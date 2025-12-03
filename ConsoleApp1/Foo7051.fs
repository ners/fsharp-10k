namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7051 = Foo of Foo7050 | Bar

[<RequireQualifiedAccess>]
module Foo7051 =
    let foo: Foo7051 = Foo7051.Foo Foo7050.foo
