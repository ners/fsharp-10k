namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7364 = Foo of Foo7363 | Bar

[<RequireQualifiedAccess>]
module Foo7364 =
    let foo: Foo7364 = Foo7364.Foo Foo7363.foo
