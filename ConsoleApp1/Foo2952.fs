namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2952 = Foo of Foo2951 | Bar

[<RequireQualifiedAccess>]
module Foo2952 =
    let foo: Foo2952 = Foo2952.Foo Foo2951.foo
