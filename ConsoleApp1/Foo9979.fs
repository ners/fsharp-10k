namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9979 = Foo of Foo9978 | Bar

[<RequireQualifiedAccess>]
module Foo9979 =
    let foo: Foo9979 = Foo9979.Foo Foo9978.foo
