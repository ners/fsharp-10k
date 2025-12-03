namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2160 = Foo of Foo2159 | Bar

[<RequireQualifiedAccess>]
module Foo2160 =
    let foo: Foo2160 = Foo2160.Foo Foo2159.foo
