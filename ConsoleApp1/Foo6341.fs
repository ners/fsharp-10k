namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6341 = Foo of Foo6340 | Bar

[<RequireQualifiedAccess>]
module Foo6341 =
    let foo: Foo6341 = Foo6341.Foo Foo6340.foo
