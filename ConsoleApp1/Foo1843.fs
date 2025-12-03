namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1843 = Foo of Foo1842 | Bar

[<RequireQualifiedAccess>]
module Foo1843 =
    let foo: Foo1843 = Foo1843.Foo Foo1842.foo
