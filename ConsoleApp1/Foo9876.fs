namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9876 = Foo of Foo9875 | Bar

[<RequireQualifiedAccess>]
module Foo9876 =
    let foo: Foo9876 = Foo9876.Foo Foo9875.foo
