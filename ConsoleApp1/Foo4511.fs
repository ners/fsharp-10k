namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4511 = Foo of Foo4510 | Bar

[<RequireQualifiedAccess>]
module Foo4511 =
    let foo: Foo4511 = Foo4511.Foo Foo4510.foo
