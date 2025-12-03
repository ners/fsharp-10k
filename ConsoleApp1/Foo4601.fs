namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4601 = Foo of Foo4600 | Bar

[<RequireQualifiedAccess>]
module Foo4601 =
    let foo: Foo4601 = Foo4601.Foo Foo4600.foo
