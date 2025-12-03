namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9576 = Foo of Foo9575 | Bar

[<RequireQualifiedAccess>]
module Foo9576 =
    let foo: Foo9576 = Foo9576.Foo Foo9575.foo
