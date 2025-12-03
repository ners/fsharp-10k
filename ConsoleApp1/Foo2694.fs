namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2694 = Foo of Foo2693 | Bar

[<RequireQualifiedAccess>]
module Foo2694 =
    let foo: Foo2694 = Foo2694.Foo Foo2693.foo
