namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4246 = Foo of Foo4245 | Bar

[<RequireQualifiedAccess>]
module Foo4246 =
    let foo: Foo4246 = Foo4246.Foo Foo4245.foo
