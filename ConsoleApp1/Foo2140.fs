namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2140 = Foo of Foo2139 | Bar

[<RequireQualifiedAccess>]
module Foo2140 =
    let foo: Foo2140 = Foo2140.Foo Foo2139.foo
