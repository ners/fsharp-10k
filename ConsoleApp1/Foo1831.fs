namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1831 = Foo of Foo1830 | Bar

[<RequireQualifiedAccess>]
module Foo1831 =
    let foo: Foo1831 = Foo1831.Foo Foo1830.foo
