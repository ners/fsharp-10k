namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2951 = Foo of Foo2950 | Bar

[<RequireQualifiedAccess>]
module Foo2951 =
    let foo: Foo2951 = Foo2951.Foo Foo2950.foo
