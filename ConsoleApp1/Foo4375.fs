namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4375 = Foo of Foo4374 | Bar

[<RequireQualifiedAccess>]
module Foo4375 =
    let foo: Foo4375 = Foo4375.Foo Foo4374.foo
