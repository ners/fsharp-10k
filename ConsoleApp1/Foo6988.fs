namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6988 = Foo of Foo6987 | Bar

[<RequireQualifiedAccess>]
module Foo6988 =
    let foo: Foo6988 = Foo6988.Foo Foo6987.foo
