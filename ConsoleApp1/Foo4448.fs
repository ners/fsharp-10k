namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4448 = Foo of Foo4447 | Bar

[<RequireQualifiedAccess>]
module Foo4448 =
    let foo: Foo4448 = Foo4448.Foo Foo4447.foo
