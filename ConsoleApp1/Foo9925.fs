namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9925 = Foo of Foo9924 | Bar

[<RequireQualifiedAccess>]
module Foo9925 =
    let foo: Foo9925 = Foo9925.Foo Foo9924.foo
