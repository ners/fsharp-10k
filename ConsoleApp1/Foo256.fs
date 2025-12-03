namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo256 = Foo of Foo255 | Bar

[<RequireQualifiedAccess>]
module Foo256 =
    let foo: Foo256 = Foo256.Foo Foo255.foo
