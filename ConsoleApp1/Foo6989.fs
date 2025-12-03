namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6989 = Foo of Foo6988 | Bar

[<RequireQualifiedAccess>]
module Foo6989 =
    let foo: Foo6989 = Foo6989.Foo Foo6988.foo
