namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7598 = Foo of Foo7597 | Bar

[<RequireQualifiedAccess>]
module Foo7598 =
    let foo: Foo7598 = Foo7598.Foo Foo7597.foo
