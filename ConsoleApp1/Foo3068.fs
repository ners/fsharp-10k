namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3068 = Foo of Foo3067 | Bar

[<RequireQualifiedAccess>]
module Foo3068 =
    let foo: Foo3068 = Foo3068.Foo Foo3067.foo
