namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo126 = Foo of Foo125 | Bar

[<RequireQualifiedAccess>]
module Foo126 =
    let foo: Foo126 = Foo126.Foo Foo125.foo
