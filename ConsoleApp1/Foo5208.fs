namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5208 = Foo of Foo5207 | Bar

[<RequireQualifiedAccess>]
module Foo5208 =
    let foo: Foo5208 = Foo5208.Foo Foo5207.foo
