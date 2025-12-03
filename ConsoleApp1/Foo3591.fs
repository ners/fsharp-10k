namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3591 = Foo of Foo3590 | Bar

[<RequireQualifiedAccess>]
module Foo3591 =
    let foo: Foo3591 = Foo3591.Foo Foo3590.foo
