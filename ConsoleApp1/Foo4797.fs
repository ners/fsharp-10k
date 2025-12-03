namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4797 = Foo of Foo4796 | Bar

[<RequireQualifiedAccess>]
module Foo4797 =
    let foo: Foo4797 = Foo4797.Foo Foo4796.foo
