namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3898 = Foo of Foo3897 | Bar

[<RequireQualifiedAccess>]
module Foo3898 =
    let foo: Foo3898 = Foo3898.Foo Foo3897.foo
