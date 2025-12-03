namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4287 = Foo of Foo4286 | Bar

[<RequireQualifiedAccess>]
module Foo4287 =
    let foo: Foo4287 = Foo4287.Foo Foo4286.foo
