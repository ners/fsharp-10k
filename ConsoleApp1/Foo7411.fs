namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7411 = Foo of Foo7410 | Bar

[<RequireQualifiedAccess>]
module Foo7411 =
    let foo: Foo7411 = Foo7411.Foo Foo7410.foo
