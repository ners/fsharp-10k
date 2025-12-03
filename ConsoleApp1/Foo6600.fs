namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6600 = Foo of Foo6599 | Bar

[<RequireQualifiedAccess>]
module Foo6600 =
    let foo: Foo6600 = Foo6600.Foo Foo6599.foo
