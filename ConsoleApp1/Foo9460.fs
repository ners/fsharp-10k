namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9460 = Foo of Foo9459 | Bar

[<RequireQualifiedAccess>]
module Foo9460 =
    let foo: Foo9460 = Foo9460.Foo Foo9459.foo
