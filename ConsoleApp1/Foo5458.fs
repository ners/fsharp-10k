namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5458 = Foo of Foo5457 | Bar

[<RequireQualifiedAccess>]
module Foo5458 =
    let foo: Foo5458 = Foo5458.Foo Foo5457.foo
