namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1847 = Foo of Foo1846 | Bar

[<RequireQualifiedAccess>]
module Foo1847 =
    let foo: Foo1847 = Foo1847.Foo Foo1846.foo
