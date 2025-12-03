namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo450 = Foo of Foo449 | Bar

[<RequireQualifiedAccess>]
module Foo450 =
    let foo: Foo450 = Foo450.Foo Foo449.foo
