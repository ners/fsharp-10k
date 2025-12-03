namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2257 = Foo of Foo2256 | Bar

[<RequireQualifiedAccess>]
module Foo2257 =
    let foo: Foo2257 = Foo2257.Foo Foo2256.foo
