namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6136 = Foo of Foo6135 | Bar

[<RequireQualifiedAccess>]
module Foo6136 =
    let foo: Foo6136 = Foo6136.Foo Foo6135.foo
