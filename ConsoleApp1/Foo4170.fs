namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4170 = Foo of Foo4169 | Bar

[<RequireQualifiedAccess>]
module Foo4170 =
    let foo: Foo4170 = Foo4170.Foo Foo4169.foo
