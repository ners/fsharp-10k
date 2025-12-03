namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7274 = Foo of Foo7273 | Bar

[<RequireQualifiedAccess>]
module Foo7274 =
    let foo: Foo7274 = Foo7274.Foo Foo7273.foo
