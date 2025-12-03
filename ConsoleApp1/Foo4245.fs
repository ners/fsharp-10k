namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4245 = Foo of Foo4244 | Bar

[<RequireQualifiedAccess>]
module Foo4245 =
    let foo: Foo4245 = Foo4245.Foo Foo4244.foo
