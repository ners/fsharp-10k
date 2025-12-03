namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo923 = Foo of Foo922 | Bar

[<RequireQualifiedAccess>]
module Foo923 =
    let foo: Foo923 = Foo923.Foo Foo922.foo
