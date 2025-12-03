namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9663 = Foo of Foo9662 | Bar

[<RequireQualifiedAccess>]
module Foo9663 =
    let foo: Foo9663 = Foo9663.Foo Foo9662.foo
