namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9174 = Foo of Foo9173 | Bar

[<RequireQualifiedAccess>]
module Foo9174 =
    let foo: Foo9174 = Foo9174.Foo Foo9173.foo
