namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3864 = Foo of Foo3863 | Bar

[<RequireQualifiedAccess>]
module Foo3864 =
    let foo: Foo3864 = Foo3864.Foo Foo3863.foo
