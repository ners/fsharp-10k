namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo950 = Foo of Foo949 | Bar

[<RequireQualifiedAccess>]
module Foo950 =
    let foo: Foo950 = Foo950.Foo Foo949.foo
