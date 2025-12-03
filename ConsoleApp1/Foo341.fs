namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo341 = Foo of Foo340 | Bar

[<RequireQualifiedAccess>]
module Foo341 =
    let foo: Foo341 = Foo341.Foo Foo340.foo
