namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4007 = Foo of Foo4006 | Bar

[<RequireQualifiedAccess>]
module Foo4007 =
    let foo: Foo4007 = Foo4007.Foo Foo4006.foo
