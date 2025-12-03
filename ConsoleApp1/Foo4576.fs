namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4576 = Foo of Foo4575 | Bar

[<RequireQualifiedAccess>]
module Foo4576 =
    let foo: Foo4576 = Foo4576.Foo Foo4575.foo
