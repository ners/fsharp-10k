namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3522 = Foo of Foo3521 | Bar

[<RequireQualifiedAccess>]
module Foo3522 =
    let foo: Foo3522 = Foo3522.Foo Foo3521.foo
