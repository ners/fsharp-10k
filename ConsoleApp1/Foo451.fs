namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo451 = Foo of Foo450 | Bar

[<RequireQualifiedAccess>]
module Foo451 =
    let foo: Foo451 = Foo451.Foo Foo450.foo
