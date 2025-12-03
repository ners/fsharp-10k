namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8627 = Foo of Foo8626 | Bar

[<RequireQualifiedAccess>]
module Foo8627 =
    let foo: Foo8627 = Foo8627.Foo Foo8626.foo
