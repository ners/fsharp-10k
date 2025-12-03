namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5473 = Foo of Foo5472 | Bar

[<RequireQualifiedAccess>]
module Foo5473 =
    let foo: Foo5473 = Foo5473.Foo Foo5472.foo
