namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2112 = Foo of Foo2111 | Bar

[<RequireQualifiedAccess>]
module Foo2112 =
    let foo: Foo2112 = Foo2112.Foo Foo2111.foo
