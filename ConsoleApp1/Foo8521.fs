namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8521 = Foo of Foo8520 | Bar

[<RequireQualifiedAccess>]
module Foo8521 =
    let foo: Foo8521 = Foo8521.Foo Foo8520.foo
