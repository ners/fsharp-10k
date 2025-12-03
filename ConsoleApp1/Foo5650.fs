namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5650 = Foo of Foo5649 | Bar

[<RequireQualifiedAccess>]
module Foo5650 =
    let foo: Foo5650 = Foo5650.Foo Foo5649.foo
