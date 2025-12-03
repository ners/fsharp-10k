namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo244 = Foo of Foo243 | Bar

[<RequireQualifiedAccess>]
module Foo244 =
    let foo: Foo244 = Foo244.Foo Foo243.foo
