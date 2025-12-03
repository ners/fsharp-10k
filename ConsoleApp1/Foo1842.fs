namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1842 = Foo of Foo1841 | Bar

[<RequireQualifiedAccess>]
module Foo1842 =
    let foo: Foo1842 = Foo1842.Foo Foo1841.foo
