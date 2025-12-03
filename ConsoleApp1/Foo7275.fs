namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7275 = Foo of Foo7274 | Bar

[<RequireQualifiedAccess>]
module Foo7275 =
    let foo: Foo7275 = Foo7275.Foo Foo7274.foo
