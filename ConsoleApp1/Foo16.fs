namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo16 = Foo of Foo15 | Bar

[<RequireQualifiedAccess>]
module Foo16 =
    let foo: Foo16 = Foo16.Foo Foo15.foo
