namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo415 = Foo of Foo414 | Bar

[<RequireQualifiedAccess>]
module Foo415 =
    let foo: Foo415 = Foo415.Foo Foo414.foo
