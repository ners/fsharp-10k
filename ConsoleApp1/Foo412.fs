namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo412 = Foo of Foo411 | Bar

[<RequireQualifiedAccess>]
module Foo412 =
    let foo: Foo412 = Foo412.Foo Foo411.foo
