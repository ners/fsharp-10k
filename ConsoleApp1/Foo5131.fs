namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5131 = Foo of Foo5130 | Bar

[<RequireQualifiedAccess>]
module Foo5131 =
    let foo: Foo5131 = Foo5131.Foo Foo5130.foo
