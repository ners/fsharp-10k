namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4798 = Foo of Foo4797 | Bar

[<RequireQualifiedAccess>]
module Foo4798 =
    let foo: Foo4798 = Foo4798.Foo Foo4797.foo
