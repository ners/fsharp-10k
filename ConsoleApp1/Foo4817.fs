namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4817 = Foo of Foo4816 | Bar

[<RequireQualifiedAccess>]
module Foo4817 =
    let foo: Foo4817 = Foo4817.Foo Foo4816.foo
