namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7658 = Foo of Foo7657 | Bar

[<RequireQualifiedAccess>]
module Foo7658 =
    let foo: Foo7658 = Foo7658.Foo Foo7657.foo
