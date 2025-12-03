namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6534 = Foo of Foo6533 | Bar

[<RequireQualifiedAccess>]
module Foo6534 =
    let foo: Foo6534 = Foo6534.Foo Foo6533.foo
