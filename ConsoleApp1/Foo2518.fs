namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2518 = Foo of Foo2517 | Bar

[<RequireQualifiedAccess>]
module Foo2518 =
    let foo: Foo2518 = Foo2518.Foo Foo2517.foo
