namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7628 = Foo of Foo7627 | Bar

[<RequireQualifiedAccess>]
module Foo7628 =
    let foo: Foo7628 = Foo7628.Foo Foo7627.foo
