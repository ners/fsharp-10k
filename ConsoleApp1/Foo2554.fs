namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2554 = Foo of Foo2553 | Bar

[<RequireQualifiedAccess>]
module Foo2554 =
    let foo: Foo2554 = Foo2554.Foo Foo2553.foo
