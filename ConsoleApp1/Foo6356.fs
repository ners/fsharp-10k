namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6356 = Foo of Foo6355 | Bar

[<RequireQualifiedAccess>]
module Foo6356 =
    let foo: Foo6356 = Foo6356.Foo Foo6355.foo
