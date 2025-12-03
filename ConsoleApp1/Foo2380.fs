namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2380 = Foo of Foo2379 | Bar

[<RequireQualifiedAccess>]
module Foo2380 =
    let foo: Foo2380 = Foo2380.Foo Foo2379.foo
