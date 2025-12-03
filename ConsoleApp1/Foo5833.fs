namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5833 = Foo of Foo5832 | Bar

[<RequireQualifiedAccess>]
module Foo5833 =
    let foo: Foo5833 = Foo5833.Foo Foo5832.foo
