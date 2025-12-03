namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4244 = Foo of Foo4243 | Bar

[<RequireQualifiedAccess>]
module Foo4244 =
    let foo: Foo4244 = Foo4244.Foo Foo4243.foo
