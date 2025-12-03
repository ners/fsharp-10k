namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo951 = Foo of Foo950 | Bar

[<RequireQualifiedAccess>]
module Foo951 =
    let foo: Foo951 = Foo951.Foo Foo950.foo
