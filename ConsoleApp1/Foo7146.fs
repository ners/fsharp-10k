namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7146 = Foo of Foo7145 | Bar

[<RequireQualifiedAccess>]
module Foo7146 =
    let foo: Foo7146 = Foo7146.Foo Foo7145.foo
