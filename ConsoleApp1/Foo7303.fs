namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7303 = Foo of Foo7302 | Bar

[<RequireQualifiedAccess>]
module Foo7303 =
    let foo: Foo7303 = Foo7303.Foo Foo7302.foo
