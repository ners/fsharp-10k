namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7833 = Foo of Foo7832 | Bar

[<RequireQualifiedAccess>]
module Foo7833 =
    let foo: Foo7833 = Foo7833.Foo Foo7832.foo
