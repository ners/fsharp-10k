namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7318 = Foo of Foo7317 | Bar

[<RequireQualifiedAccess>]
module Foo7318 =
    let foo: Foo7318 = Foo7318.Foo Foo7317.foo
