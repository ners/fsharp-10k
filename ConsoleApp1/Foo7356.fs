namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7356 = Foo of Foo7355 | Bar

[<RequireQualifiedAccess>]
module Foo7356 =
    let foo: Foo7356 = Foo7356.Foo Foo7355.foo
