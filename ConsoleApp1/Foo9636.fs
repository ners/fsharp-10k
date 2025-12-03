namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9636 = Foo of Foo9635 | Bar

[<RequireQualifiedAccess>]
module Foo9636 =
    let foo: Foo9636 = Foo9636.Foo Foo9635.foo
