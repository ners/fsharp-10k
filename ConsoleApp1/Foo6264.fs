namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6264 = Foo of Foo6263 | Bar

[<RequireQualifiedAccess>]
module Foo6264 =
    let foo: Foo6264 = Foo6264.Foo Foo6263.foo
