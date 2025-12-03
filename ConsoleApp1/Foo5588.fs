namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5588 = Foo of Foo5587 | Bar

[<RequireQualifiedAccess>]
module Foo5588 =
    let foo: Foo5588 = Foo5588.Foo Foo5587.foo
