namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7591 = Foo of Foo7590 | Bar

[<RequireQualifiedAccess>]
module Foo7591 =
    let foo: Foo7591 = Foo7591.Foo Foo7590.foo
