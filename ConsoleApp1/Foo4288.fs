namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4288 = Foo of Foo4287 | Bar

[<RequireQualifiedAccess>]
module Foo4288 =
    let foo: Foo4288 = Foo4288.Foo Foo4287.foo
