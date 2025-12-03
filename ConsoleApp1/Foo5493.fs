namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5493 = Foo of Foo5492 | Bar

[<RequireQualifiedAccess>]
module Foo5493 =
    let foo: Foo5493 = Foo5493.Foo Foo5492.foo
