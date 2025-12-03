namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2074 = Foo of Foo2073 | Bar

[<RequireQualifiedAccess>]
module Foo2074 =
    let foo: Foo2074 = Foo2074.Foo Foo2073.foo
