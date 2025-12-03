namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6533 = Foo of Foo6532 | Bar

[<RequireQualifiedAccess>]
module Foo6533 =
    let foo: Foo6533 = Foo6533.Foo Foo6532.foo
