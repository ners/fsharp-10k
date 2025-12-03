namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9828 = Foo of Foo9827 | Bar

[<RequireQualifiedAccess>]
module Foo9828 =
    let foo: Foo9828 = Foo9828.Foo Foo9827.foo
