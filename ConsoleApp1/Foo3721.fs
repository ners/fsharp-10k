namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3721 = Foo of Foo3720 | Bar

[<RequireQualifiedAccess>]
module Foo3721 =
    let foo: Foo3721 = Foo3721.Foo Foo3720.foo
