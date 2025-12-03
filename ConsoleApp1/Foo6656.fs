namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6656 = Foo of Foo6655 | Bar

[<RequireQualifiedAccess>]
module Foo6656 =
    let foo: Foo6656 = Foo6656.Foo Foo6655.foo
