namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4066 = Foo of Foo4065 | Bar

[<RequireQualifiedAccess>]
module Foo4066 =
    let foo: Foo4066 = Foo4066.Foo Foo4065.foo
