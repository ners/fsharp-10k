namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5265 = Foo of Foo5264 | Bar

[<RequireQualifiedAccess>]
module Foo5265 =
    let foo: Foo5265 = Foo5265.Foo Foo5264.foo
