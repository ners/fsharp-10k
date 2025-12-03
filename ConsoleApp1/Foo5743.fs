namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5743 = Foo of Foo5742 | Bar

[<RequireQualifiedAccess>]
module Foo5743 =
    let foo: Foo5743 = Foo5743.Foo Foo5742.foo
