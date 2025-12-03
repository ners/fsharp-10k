namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4051 = Foo of Foo4050 | Bar

[<RequireQualifiedAccess>]
module Foo4051 =
    let foo: Foo4051 = Foo4051.Foo Foo4050.foo
