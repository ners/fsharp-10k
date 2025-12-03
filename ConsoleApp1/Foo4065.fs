namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4065 = Foo of Foo4064 | Bar

[<RequireQualifiedAccess>]
module Foo4065 =
    let foo: Foo4065 = Foo4065.Foo Foo4064.foo
