namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4485 = Foo of Foo4484 | Bar

[<RequireQualifiedAccess>]
module Foo4485 =
    let foo: Foo4485 = Foo4485.Foo Foo4484.foo
