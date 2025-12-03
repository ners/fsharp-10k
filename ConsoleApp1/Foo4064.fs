namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4064 = Foo of Foo4063 | Bar

[<RequireQualifiedAccess>]
module Foo4064 =
    let foo: Foo4064 = Foo4064.Foo Foo4063.foo
