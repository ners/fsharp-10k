namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5629 = Foo of Foo5628 | Bar

[<RequireQualifiedAccess>]
module Foo5629 =
    let foo: Foo5629 = Foo5629.Foo Foo5628.foo
