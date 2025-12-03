namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3722 = Foo of Foo3721 | Bar

[<RequireQualifiedAccess>]
module Foo3722 =
    let foo: Foo3722 = Foo3722.Foo Foo3721.foo
