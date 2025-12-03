namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8963 = Foo of Foo8962 | Bar

[<RequireQualifiedAccess>]
module Foo8963 =
    let foo: Foo8963 = Foo8963.Foo Foo8962.foo
