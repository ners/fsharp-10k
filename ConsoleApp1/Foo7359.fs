namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7359 = Foo of Foo7358 | Bar

[<RequireQualifiedAccess>]
module Foo7359 =
    let foo: Foo7359 = Foo7359.Foo Foo7358.foo
