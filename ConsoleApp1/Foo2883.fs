namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2883 = Foo of Foo2882 | Bar

[<RequireQualifiedAccess>]
module Foo2883 =
    let foo: Foo2883 = Foo2883.Foo Foo2882.foo
