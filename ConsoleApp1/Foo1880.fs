namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1880 = Foo of Foo1879 | Bar

[<RequireQualifiedAccess>]
module Foo1880 =
    let foo: Foo1880 = Foo1880.Foo Foo1879.foo
