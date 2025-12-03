namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3067 = Foo of Foo3066 | Bar

[<RequireQualifiedAccess>]
module Foo3067 =
    let foo: Foo3067 = Foo3067.Foo Foo3066.foo
