namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4500 = Foo of Foo4499 | Bar

[<RequireQualifiedAccess>]
module Foo4500 =
    let foo: Foo4500 = Foo4500.Foo Foo4499.foo
