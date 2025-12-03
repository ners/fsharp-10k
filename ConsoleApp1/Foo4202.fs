namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4202 = Foo of Foo4201 | Bar

[<RequireQualifiedAccess>]
module Foo4202 =
    let foo: Foo4202 = Foo4202.Foo Foo4201.foo
