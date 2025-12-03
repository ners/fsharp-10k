namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8950 = Foo of Foo8949 | Bar

[<RequireQualifiedAccess>]
module Foo8950 =
    let foo: Foo8950 = Foo8950.Foo Foo8949.foo
