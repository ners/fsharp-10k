namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9995 = Foo of Foo9994 | Bar

[<RequireQualifiedAccess>]
module Foo9995 =
    let foo: Foo9995 = Foo9995.Foo Foo9994.foo
