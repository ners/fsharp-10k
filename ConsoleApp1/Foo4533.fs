namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4533 = Foo of Foo4532 | Bar

[<RequireQualifiedAccess>]
module Foo4533 =
    let foo: Foo4533 = Foo4533.Foo Foo4532.foo
