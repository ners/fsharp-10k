namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4117 = Foo of Foo4116 | Bar

[<RequireQualifiedAccess>]
module Foo4117 =
    let foo: Foo4117 = Foo4117.Foo Foo4116.foo
