namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5632 = Foo of Foo5631 | Bar

[<RequireQualifiedAccess>]
module Foo5632 =
    let foo: Foo5632 = Foo5632.Foo Foo5631.foo
