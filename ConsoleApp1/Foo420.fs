namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo420 = Foo of Foo419 | Bar

[<RequireQualifiedAccess>]
module Foo420 =
    let foo: Foo420 = Foo420.Foo Foo419.foo
