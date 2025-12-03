namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4116 = Foo of Foo4115 | Bar

[<RequireQualifiedAccess>]
module Foo4116 =
    let foo: Foo4116 = Foo4116.Foo Foo4115.foo
