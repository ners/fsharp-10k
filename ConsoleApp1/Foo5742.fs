namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5742 = Foo of Foo5741 | Bar

[<RequireQualifiedAccess>]
module Foo5742 =
    let foo: Foo5742 = Foo5742.Foo Foo5741.foo
