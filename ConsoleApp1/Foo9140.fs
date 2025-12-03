namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9140 = Foo of Foo9139 | Bar

[<RequireQualifiedAccess>]
module Foo9140 =
    let foo: Foo9140 = Foo9140.Foo Foo9139.foo
