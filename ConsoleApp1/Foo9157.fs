namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9157 = Foo of Foo9156 | Bar

[<RequireQualifiedAccess>]
module Foo9157 =
    let foo: Foo9157 = Foo9157.Foo Foo9156.foo
