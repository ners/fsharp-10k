namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4506 = Foo of Foo4505 | Bar

[<RequireQualifiedAccess>]
module Foo4506 =
    let foo: Foo4506 = Foo4506.Foo Foo4505.foo
