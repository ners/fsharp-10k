namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9097 = Foo of Foo9096 | Bar

[<RequireQualifiedAccess>]
module Foo9097 =
    let foo: Foo9097 = Foo9097.Foo Foo9096.foo
