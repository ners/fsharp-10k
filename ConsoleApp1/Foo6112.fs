namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6112 = Foo of Foo6111 | Bar

[<RequireQualifiedAccess>]
module Foo6112 =
    let foo: Foo6112 = Foo6112.Foo Foo6111.foo
