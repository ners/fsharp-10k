namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2120 = Foo of Foo2119 | Bar

[<RequireQualifiedAccess>]
module Foo2120 =
    let foo: Foo2120 = Foo2120.Foo Foo2119.foo
