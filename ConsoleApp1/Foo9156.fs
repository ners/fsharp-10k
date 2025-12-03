namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9156 = Foo of Foo9155 | Bar

[<RequireQualifiedAccess>]
module Foo9156 =
    let foo: Foo9156 = Foo9156.Foo Foo9155.foo
