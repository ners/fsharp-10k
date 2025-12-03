namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9868 = Foo of Foo9867 | Bar

[<RequireQualifiedAccess>]
module Foo9868 =
    let foo: Foo9868 = Foo9868.Foo Foo9867.foo
