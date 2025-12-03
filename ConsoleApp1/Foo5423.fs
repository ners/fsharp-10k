namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5423 = Foo of Foo5422 | Bar

[<RequireQualifiedAccess>]
module Foo5423 =
    let foo: Foo5423 = Foo5423.Foo Foo5422.foo
