namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9863 = Foo of Foo9862 | Bar

[<RequireQualifiedAccess>]
module Foo9863 =
    let foo: Foo9863 = Foo9863.Foo Foo9862.foo
