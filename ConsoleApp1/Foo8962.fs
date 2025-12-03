namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8962 = Foo of Foo8961 | Bar

[<RequireQualifiedAccess>]
module Foo8962 =
    let foo: Foo8962 = Foo8962.Foo Foo8961.foo
