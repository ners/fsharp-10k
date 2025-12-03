namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8951 = Foo of Foo8950 | Bar

[<RequireQualifiedAccess>]
module Foo8951 =
    let foo: Foo8951 = Foo8951.Foo Foo8950.foo
