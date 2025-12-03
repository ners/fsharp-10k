namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7360 = Foo of Foo7359 | Bar

[<RequireQualifiedAccess>]
module Foo7360 =
    let foo: Foo7360 = Foo7360.Foo Foo7359.foo
