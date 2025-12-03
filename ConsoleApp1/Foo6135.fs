namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6135 = Foo of Foo6134 | Bar

[<RequireQualifiedAccess>]
module Foo6135 =
    let foo: Foo6135 = Foo6135.Foo Foo6134.foo
