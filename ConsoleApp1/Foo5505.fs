namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5505 = Foo of Foo5504 | Bar

[<RequireQualifiedAccess>]
module Foo5505 =
    let foo: Foo5505 = Foo5505.Foo Foo5504.foo
