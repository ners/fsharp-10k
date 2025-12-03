namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo496 = Foo of Foo495 | Bar

[<RequireQualifiedAccess>]
module Foo496 =
    let foo: Foo496 = Foo496.Foo Foo495.foo
