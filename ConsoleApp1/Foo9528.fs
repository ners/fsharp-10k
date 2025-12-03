namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9528 = Foo of Foo9527 | Bar

[<RequireQualifiedAccess>]
module Foo9528 =
    let foo: Foo9528 = Foo9528.Foo Foo9527.foo
