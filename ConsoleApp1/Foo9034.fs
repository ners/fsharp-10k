namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9034 = Foo of Foo9033 | Bar

[<RequireQualifiedAccess>]
module Foo9034 =
    let foo: Foo9034 = Foo9034.Foo Foo9033.foo
