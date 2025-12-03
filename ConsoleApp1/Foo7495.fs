namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7495 = Foo of Foo7494 | Bar

[<RequireQualifiedAccess>]
module Foo7495 =
    let foo: Foo7495 = Foo7495.Foo Foo7494.foo
