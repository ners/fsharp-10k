namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7592 = Foo of Foo7591 | Bar

[<RequireQualifiedAccess>]
module Foo7592 =
    let foo: Foo7592 = Foo7592.Foo Foo7591.foo
