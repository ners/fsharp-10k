namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2576 = Foo of Foo2575 | Bar

[<RequireQualifiedAccess>]
module Foo2576 =
    let foo: Foo2576 = Foo2576.Foo Foo2575.foo
