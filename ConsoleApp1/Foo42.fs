namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo42 = Foo of Foo41 | Bar

[<RequireQualifiedAccess>]
module Foo42 =
    let foo: Foo42 = Foo42.Foo Foo41.foo
