namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6412 = Foo of Foo6411 | Bar

[<RequireQualifiedAccess>]
module Foo6412 =
    let foo: Foo6412 = Foo6412.Foo Foo6411.foo
