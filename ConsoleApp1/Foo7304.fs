namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7304 = Foo of Foo7303 | Bar

[<RequireQualifiedAccess>]
module Foo7304 =
    let foo: Foo7304 = Foo7304.Foo Foo7303.foo
