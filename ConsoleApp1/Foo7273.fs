namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7273 = Foo of Foo7272 | Bar

[<RequireQualifiedAccess>]
module Foo7273 =
    let foo: Foo7273 = Foo7273.Foo Foo7272.foo
