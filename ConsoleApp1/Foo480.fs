namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo480 = Foo of Foo479 | Bar

[<RequireQualifiedAccess>]
module Foo480 =
    let foo: Foo480 = Foo480.Foo Foo479.foo
