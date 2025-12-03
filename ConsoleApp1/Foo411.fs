namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo411 = Foo of Foo410 | Bar

[<RequireQualifiedAccess>]
module Foo411 =
    let foo: Foo411 = Foo411.Foo Foo410.foo
