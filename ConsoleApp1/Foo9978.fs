namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9978 = Foo of Foo9977 | Bar

[<RequireQualifiedAccess>]
module Foo9978 =
    let foo: Foo9978 = Foo9978.Foo Foo9977.foo
