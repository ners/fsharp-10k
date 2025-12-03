namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7474 = Foo of Foo7473 | Bar

[<RequireQualifiedAccess>]
module Foo7474 =
    let foo: Foo7474 = Foo7474.Foo Foo7473.foo
