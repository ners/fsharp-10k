namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1881 = Foo of Foo1880 | Bar

[<RequireQualifiedAccess>]
module Foo1881 =
    let foo: Foo1881 = Foo1881.Foo Foo1880.foo
