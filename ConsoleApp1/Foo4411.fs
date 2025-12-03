namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4411 = Foo of Foo4410 | Bar

[<RequireQualifiedAccess>]
module Foo4411 =
    let foo: Foo4411 = Foo4411.Foo Foo4410.foo
