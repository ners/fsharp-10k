namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4008 = Foo of Foo4007 | Bar

[<RequireQualifiedAccess>]
module Foo4008 =
    let foo: Foo4008 = Foo4008.Foo Foo4007.foo
