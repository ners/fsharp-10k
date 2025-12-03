namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5620 = Foo of Foo5619 | Bar

[<RequireQualifiedAccess>]
module Foo5620 =
    let foo: Foo5620 = Foo5620.Foo Foo5619.foo
