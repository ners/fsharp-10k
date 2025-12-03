namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5065 = Foo of Foo5064 | Bar

[<RequireQualifiedAccess>]
module Foo5065 =
    let foo: Foo5065 = Foo5065.Foo Foo5064.foo
