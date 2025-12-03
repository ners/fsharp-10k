namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7365 = Foo of Foo7364 | Bar

[<RequireQualifiedAccess>]
module Foo7365 =
    let foo: Foo7365 = Foo7365.Foo Foo7364.foo
