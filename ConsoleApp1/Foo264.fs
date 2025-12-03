namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo264 = Foo of Foo263 | Bar

[<RequireQualifiedAccess>]
module Foo264 =
    let foo: Foo264 = Foo264.Foo Foo263.foo
