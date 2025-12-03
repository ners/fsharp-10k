namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6411 = Foo of Foo6410 | Bar

[<RequireQualifiedAccess>]
module Foo6411 =
    let foo: Foo6411 = Foo6411.Foo Foo6410.foo
