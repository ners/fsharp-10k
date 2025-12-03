namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3881 = Foo of Foo3880 | Bar

[<RequireQualifiedAccess>]
module Foo3881 =
    let foo: Foo3881 = Foo3881.Foo Foo3880.foo
