namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2141 = Foo of Foo2140 | Bar

[<RequireQualifiedAccess>]
module Foo2141 =
    let foo: Foo2141 = Foo2141.Foo Foo2140.foo
