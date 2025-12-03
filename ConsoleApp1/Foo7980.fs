namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7980 = Foo of Foo7979 | Bar

[<RequireQualifiedAccess>]
module Foo7980 =
    let foo: Foo7980 = Foo7980.Foo Foo7979.foo
