namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo141 = Foo of Foo140 | Bar

[<RequireQualifiedAccess>]
module Foo141 =
    let foo: Foo141 = Foo141.Foo Foo140.foo
