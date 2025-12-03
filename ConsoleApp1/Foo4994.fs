namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4994 = Foo of Foo4993 | Bar

[<RequireQualifiedAccess>]
module Foo4994 =
    let foo: Foo4994 = Foo4994.Foo Foo4993.foo
