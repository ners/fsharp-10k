namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo479 = Foo of Foo478 | Bar

[<RequireQualifiedAccess>]
module Foo479 =
    let foo: Foo479 = Foo479.Foo Foo478.foo
