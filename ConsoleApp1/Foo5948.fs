namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5948 = Foo of Foo5947 | Bar

[<RequireQualifiedAccess>]
module Foo5948 =
    let foo: Foo5948 = Foo5948.Foo Foo5947.foo
