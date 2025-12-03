namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9260 = Foo of Foo9259 | Bar

[<RequireQualifiedAccess>]
module Foo9260 =
    let foo: Foo9260 = Foo9260.Foo Foo9259.foo
