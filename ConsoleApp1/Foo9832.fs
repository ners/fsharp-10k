namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9832 = Foo of Foo9831 | Bar

[<RequireQualifiedAccess>]
module Foo9832 =
    let foo: Foo9832 = Foo9832.Foo Foo9831.foo
