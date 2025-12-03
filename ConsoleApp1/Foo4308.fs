namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4308 = Foo of Foo4307 | Bar

[<RequireQualifiedAccess>]
module Foo4308 =
    let foo: Foo4308 = Foo4308.Foo Foo4307.foo
