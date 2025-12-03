namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9708 = Foo of Foo9707 | Bar

[<RequireQualifiedAccess>]
module Foo9708 =
    let foo: Foo9708 = Foo9708.Foo Foo9707.foo
