namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4519 = Foo of Foo4518 | Bar

[<RequireQualifiedAccess>]
module Foo4519 =
    let foo: Foo4519 = Foo4519.Foo Foo4518.foo
