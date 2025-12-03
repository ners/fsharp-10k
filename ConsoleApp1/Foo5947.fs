namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5947 = Foo of Foo5946 | Bar

[<RequireQualifiedAccess>]
module Foo5947 =
    let foo: Foo5947 = Foo5947.Foo Foo5946.foo
