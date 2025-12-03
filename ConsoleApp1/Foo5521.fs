namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5521 = Foo of Foo5520 | Bar

[<RequireQualifiedAccess>]
module Foo5521 =
    let foo: Foo5521 = Foo5521.Foo Foo5520.foo
