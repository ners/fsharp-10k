namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9974 = Foo of Foo9973 | Bar

[<RequireQualifiedAccess>]
module Foo9974 =
    let foo: Foo9974 = Foo9974.Foo Foo9973.foo
