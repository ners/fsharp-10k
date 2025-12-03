namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9527 = Foo of Foo9526 | Bar

[<RequireQualifiedAccess>]
module Foo9527 =
    let foo: Foo9527 = Foo9527.Foo Foo9526.foo
