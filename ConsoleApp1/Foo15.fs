namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo15 = Foo of Foo14 | Bar

[<RequireQualifiedAccess>]
module Foo15 =
    let foo: Foo15 = Foo15.Foo Foo14.foo
