namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4118 = Foo of Foo4117 | Bar

[<RequireQualifiedAccess>]
module Foo4118 =
    let foo: Foo4118 = Foo4118.Foo Foo4117.foo
