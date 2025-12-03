namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5628 = Foo of Foo5627 | Bar

[<RequireQualifiedAccess>]
module Foo5628 =
    let foo: Foo5628 = Foo5628.Foo Foo5627.foo
