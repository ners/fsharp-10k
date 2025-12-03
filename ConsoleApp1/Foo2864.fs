namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2864 = Foo of Foo2863 | Bar

[<RequireQualifiedAccess>]
module Foo2864 =
    let foo: Foo2864 = Foo2864.Foo Foo2863.foo
