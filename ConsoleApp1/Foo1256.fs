namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1256 = Foo of Foo1255 | Bar

[<RequireQualifiedAccess>]
module Foo1256 =
    let foo: Foo1256 = Foo1256.Foo Foo1255.foo
