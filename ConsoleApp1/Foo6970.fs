namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6970 = Foo of Foo6969 | Bar

[<RequireQualifiedAccess>]
module Foo6970 =
    let foo: Foo6970 = Foo6970.Foo Foo6969.foo
