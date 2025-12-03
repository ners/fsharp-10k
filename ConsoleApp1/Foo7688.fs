namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7688 = Foo of Foo7687 | Bar

[<RequireQualifiedAccess>]
module Foo7688 =
    let foo: Foo7688 = Foo7688.Foo Foo7687.foo
