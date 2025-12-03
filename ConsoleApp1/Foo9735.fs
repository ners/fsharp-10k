namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9735 = Foo of Foo9734 | Bar

[<RequireQualifiedAccess>]
module Foo9735 =
    let foo: Foo9735 = Foo9735.Foo Foo9734.foo
