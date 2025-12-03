namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9707 = Foo of Foo9706 | Bar

[<RequireQualifiedAccess>]
module Foo9707 =
    let foo: Foo9707 = Foo9707.Foo Foo9706.foo
