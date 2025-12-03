namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1527 = Foo of Foo1526 | Bar

[<RequireQualifiedAccess>]
module Foo1527 =
    let foo: Foo1527 = Foo1527.Foo Foo1526.foo
