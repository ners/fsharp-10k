namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9095 = Foo of Foo9094 | Bar

[<RequireQualifiedAccess>]
module Foo9095 =
    let foo: Foo9095 = Foo9095.Foo Foo9094.foo
