namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9829 = Foo of Foo9828 | Bar

[<RequireQualifiedAccess>]
module Foo9829 =
    let foo: Foo9829 = Foo9829.Foo Foo9828.foo
