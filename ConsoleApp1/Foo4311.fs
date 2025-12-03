namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4311 = Foo of Foo4310 | Bar

[<RequireQualifiedAccess>]
module Foo4311 =
    let foo: Foo4311 = Foo4311.Foo Foo4310.foo
