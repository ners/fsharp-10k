namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo924 = Foo of Foo923 | Bar

[<RequireQualifiedAccess>]
module Foo924 =
    let foo: Foo924 = Foo924.Foo Foo923.foo
