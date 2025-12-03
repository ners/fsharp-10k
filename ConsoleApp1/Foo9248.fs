namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9248 = Foo of Foo9247 | Bar

[<RequireQualifiedAccess>]
module Foo9248 =
    let foo: Foo9248 = Foo9248.Foo Foo9247.foo
