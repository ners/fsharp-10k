namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7605 = Foo of Foo7604 | Bar

[<RequireQualifiedAccess>]
module Foo7605 =
    let foo: Foo7605 = Foo7605.Foo Foo7604.foo
