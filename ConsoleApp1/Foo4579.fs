namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4579 = Foo of Foo4578 | Bar

[<RequireQualifiedAccess>]
module Foo4579 =
    let foo: Foo4579 = Foo4579.Foo Foo4578.foo
