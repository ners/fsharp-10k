namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo287 = Foo of Foo286 | Bar

[<RequireQualifiedAccess>]
module Foo287 =
    let foo: Foo287 = Foo287.Foo Foo286.foo
