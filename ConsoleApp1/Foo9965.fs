namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9965 = Foo of Foo9964 | Bar

[<RequireQualifiedAccess>]
module Foo9965 =
    let foo: Foo9965 = Foo9965.Foo Foo9964.foo
