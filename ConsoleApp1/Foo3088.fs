namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3088 = Foo of Foo3087 | Bar

[<RequireQualifiedAccess>]
module Foo3088 =
    let foo: Foo3088 = Foo3088.Foo Foo3087.foo
