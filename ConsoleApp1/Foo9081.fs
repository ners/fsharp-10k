namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9081 = Foo of Foo9080 | Bar

[<RequireQualifiedAccess>]
module Foo9081 =
    let foo: Foo9081 = Foo9081.Foo Foo9080.foo
