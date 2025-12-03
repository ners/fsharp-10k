namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9098 = Foo of Foo9097 | Bar

[<RequireQualifiedAccess>]
module Foo9098 =
    let foo: Foo9098 = Foo9098.Foo Foo9097.foo
