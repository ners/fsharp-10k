namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8462 = Foo of Foo8461 | Bar

[<RequireQualifiedAccess>]
module Foo8462 =
    let foo: Foo8462 = Foo8462.Foo Foo8461.foo
