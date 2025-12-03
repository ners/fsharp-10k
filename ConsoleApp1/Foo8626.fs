namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8626 = Foo of Foo8625 | Bar

[<RequireQualifiedAccess>]
module Foo8626 =
    let foo: Foo8626 = Foo8626.Foo Foo8625.foo
