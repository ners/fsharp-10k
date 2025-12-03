namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9744 = Foo of Foo9743 | Bar

[<RequireQualifiedAccess>]
module Foo9744 =
    let foo: Foo9744 = Foo9744.Foo Foo9743.foo
