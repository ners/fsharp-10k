namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5051 = Foo of Foo5050 | Bar

[<RequireQualifiedAccess>]
module Foo5051 =
    let foo: Foo5051 = Foo5051.Foo Foo5050.foo
