namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4624 = Foo of Foo4623 | Bar

[<RequireQualifiedAccess>]
module Foo4624 =
    let foo: Foo4624 = Foo4624.Foo Foo4623.foo
