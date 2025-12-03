namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9410 = Foo of Foo9409 | Bar

[<RequireQualifiedAccess>]
module Foo9410 =
    let foo: Foo9410 = Foo9410.Foo Foo9409.foo
