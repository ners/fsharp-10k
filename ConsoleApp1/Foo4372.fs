namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4372 = Foo of Foo4371 | Bar

[<RequireQualifiedAccess>]
module Foo4372 =
    let foo: Foo4372 = Foo4372.Foo Foo4371.foo
