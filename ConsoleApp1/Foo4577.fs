namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4577 = Foo of Foo4576 | Bar

[<RequireQualifiedAccess>]
module Foo4577 =
    let foo: Foo4577 = Foo4577.Foo Foo4576.foo
