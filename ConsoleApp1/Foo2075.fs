namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2075 = Foo of Foo2074 | Bar

[<RequireQualifiedAccess>]
module Foo2075 =
    let foo: Foo2075 = Foo2075.Foo Foo2074.foo
