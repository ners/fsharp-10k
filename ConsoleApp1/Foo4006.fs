namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4006 = Foo of Foo4005 | Bar

[<RequireQualifiedAccess>]
module Foo4006 =
    let foo: Foo4006 = Foo4006.Foo Foo4005.foo
