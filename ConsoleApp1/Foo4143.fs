namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4143 = Foo of Foo4142 | Bar

[<RequireQualifiedAccess>]
module Foo4143 =
    let foo: Foo4143 = Foo4143.Foo Foo4142.foo
