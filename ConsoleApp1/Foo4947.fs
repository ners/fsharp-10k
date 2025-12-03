namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4947 = Foo of Foo4946 | Bar

[<RequireQualifiedAccess>]
module Foo4947 =
    let foo: Foo4947 = Foo4947.Foo Foo4946.foo
