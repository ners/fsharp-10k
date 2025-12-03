namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5705 = Foo of Foo5704 | Bar

[<RequireQualifiedAccess>]
module Foo5705 =
    let foo: Foo5705 = Foo5705.Foo Foo5704.foo
