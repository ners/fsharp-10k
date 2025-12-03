namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7389 = Foo of Foo7388 | Bar

[<RequireQualifiedAccess>]
module Foo7389 =
    let foo: Foo7389 = Foo7389.Foo Foo7388.foo
