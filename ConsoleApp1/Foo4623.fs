namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4623 = Foo of Foo4622 | Bar

[<RequireQualifiedAccess>]
module Foo4623 =
    let foo: Foo4623 = Foo4623.Foo Foo4622.foo
