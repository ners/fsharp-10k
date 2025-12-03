namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4312 = Foo of Foo4311 | Bar

[<RequireQualifiedAccess>]
module Foo4312 =
    let foo: Foo4312 = Foo4312.Foo Foo4311.foo
