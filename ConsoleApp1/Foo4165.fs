namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4165 = Foo of Foo4164 | Bar

[<RequireQualifiedAccess>]
module Foo4165 =
    let foo: Foo4165 = Foo4165.Foo Foo4164.foo
