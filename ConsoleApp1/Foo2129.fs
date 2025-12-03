namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2129 = Foo of Foo2128 | Bar

[<RequireQualifiedAccess>]
module Foo2129 =
    let foo: Foo2129 = Foo2129.Foo Foo2128.foo
