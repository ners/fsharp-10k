namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6265 = Foo of Foo6264 | Bar

[<RequireQualifiedAccess>]
module Foo6265 =
    let foo: Foo6265 = Foo6265.Foo Foo6264.foo
