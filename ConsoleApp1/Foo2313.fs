namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2313 = Foo of Foo2312 | Bar

[<RequireQualifiedAccess>]
module Foo2313 =
    let foo: Foo2313 = Foo2313.Foo Foo2312.foo
