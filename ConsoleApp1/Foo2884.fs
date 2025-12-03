namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2884 = Foo of Foo2883 | Bar

[<RequireQualifiedAccess>]
module Foo2884 =
    let foo: Foo2884 = Foo2884.Foo Foo2883.foo
