namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4158 = Foo of Foo4157 | Bar

[<RequireQualifiedAccess>]
module Foo4158 =
    let foo: Foo4158 = Foo4158.Foo Foo4157.foo
