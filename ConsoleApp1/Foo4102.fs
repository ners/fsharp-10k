namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4102 = Foo of Foo4101 | Bar

[<RequireQualifiedAccess>]
module Foo4102 =
    let foo: Foo4102 = Foo4102.Foo Foo4101.foo
