namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6527 = Foo of Foo6526 | Bar

[<RequireQualifiedAccess>]
module Foo6527 =
    let foo: Foo6527 = Foo6527.Foo Foo6526.foo
