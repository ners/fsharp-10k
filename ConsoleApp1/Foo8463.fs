namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8463 = Foo of Foo8462 | Bar

[<RequireQualifiedAccess>]
module Foo8463 =
    let foo: Foo8463 = Foo8463.Foo Foo8462.foo
