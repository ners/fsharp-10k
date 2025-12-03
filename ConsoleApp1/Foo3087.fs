namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3087 = Foo of Foo3086 | Bar

[<RequireQualifiedAccess>]
module Foo3087 =
    let foo: Foo3087 = Foo3087.Foo Foo3086.foo
