namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6355 = Foo of Foo6354 | Bar

[<RequireQualifiedAccess>]
module Foo6355 =
    let foo: Foo6355 = Foo6355.Foo Foo6354.foo
