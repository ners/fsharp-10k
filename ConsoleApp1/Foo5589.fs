namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5589 = Foo of Foo5588 | Bar

[<RequireQualifiedAccess>]
module Foo5589 =
    let foo: Foo5589 = Foo5589.Foo Foo5588.foo
