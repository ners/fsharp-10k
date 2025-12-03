namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2466 = Foo of Foo2465 | Bar

[<RequireQualifiedAccess>]
module Foo2466 =
    let foo: Foo2466 = Foo2466.Foo Foo2465.foo
