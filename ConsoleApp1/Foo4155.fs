namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4155 = Foo of Foo4154 | Bar

[<RequireQualifiedAccess>]
module Foo4155 =
    let foo: Foo4155 = Foo4155.Foo Foo4154.foo
