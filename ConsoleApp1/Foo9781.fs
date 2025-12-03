namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9781 = Foo of Foo9780 | Bar

[<RequireQualifiedAccess>]
module Foo9781 =
    let foo: Foo9781 = Foo9781.Foo Foo9780.foo
