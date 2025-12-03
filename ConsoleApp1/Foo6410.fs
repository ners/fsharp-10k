namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6410 = Foo of Foo6409 | Bar

[<RequireQualifiedAccess>]
module Foo6410 =
    let foo: Foo6410 = Foo6410.Foo Foo6409.foo
