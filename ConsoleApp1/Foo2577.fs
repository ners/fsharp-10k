namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2577 = Foo of Foo2576 | Bar

[<RequireQualifiedAccess>]
module Foo2577 =
    let foo: Foo2577 = Foo2577.Foo Foo2576.foo
