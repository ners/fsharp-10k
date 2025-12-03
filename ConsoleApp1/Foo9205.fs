namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9205 = Foo of Foo9204 | Bar

[<RequireQualifiedAccess>]
module Foo9205 =
    let foo: Foo9205 = Foo9205.Foo Foo9204.foo
