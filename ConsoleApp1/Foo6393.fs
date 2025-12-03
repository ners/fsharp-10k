namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6393 = Foo of Foo6392 | Bar

[<RequireQualifiedAccess>]
module Foo6393 =
    let foo: Foo6393 = Foo6393.Foo Foo6392.foo
