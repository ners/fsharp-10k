namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4243 = Foo of Foo4242 | Bar

[<RequireQualifiedAccess>]
module Foo4243 =
    let foo: Foo4243 = Foo4243.Foo Foo4242.foo
