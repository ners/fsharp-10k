namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4142 = Foo of Foo4141 | Bar

[<RequireQualifiedAccess>]
module Foo4142 =
    let foo: Foo4142 = Foo4142.Foo Foo4141.foo
