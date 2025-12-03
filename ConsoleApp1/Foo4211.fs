namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4211 = Foo of Foo4210 | Bar

[<RequireQualifiedAccess>]
module Foo4211 =
    let foo: Foo4211 = Foo4211.Foo Foo4210.foo
