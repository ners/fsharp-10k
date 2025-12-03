namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2730 = Foo of Foo2729 | Bar

[<RequireQualifiedAccess>]
module Foo2730 =
    let foo: Foo2730 = Foo2730.Foo Foo2729.foo
