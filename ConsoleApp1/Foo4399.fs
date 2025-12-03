namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4399 = Foo of Foo4398 | Bar

[<RequireQualifiedAccess>]
module Foo4399 =
    let foo: Foo4399 = Foo4399.Foo Foo4398.foo
