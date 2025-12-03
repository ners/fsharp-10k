namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4602 = Foo of Foo4601 | Bar

[<RequireQualifiedAccess>]
module Foo4602 =
    let foo: Foo4602 = Foo4602.Foo Foo4601.foo
