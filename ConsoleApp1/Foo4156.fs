namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4156 = Foo of Foo4155 | Bar

[<RequireQualifiedAccess>]
module Foo4156 =
    let foo: Foo4156 = Foo4156.Foo Foo4155.foo
