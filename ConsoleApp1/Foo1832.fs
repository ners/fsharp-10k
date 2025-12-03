namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1832 = Foo of Foo1831 | Bar

[<RequireQualifiedAccess>]
module Foo1832 =
    let foo: Foo1832 = Foo1832.Foo Foo1831.foo
