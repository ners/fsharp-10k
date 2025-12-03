namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4510 = Foo of Foo4509 | Bar

[<RequireQualifiedAccess>]
module Foo4510 =
    let foo: Foo4510 = Foo4510.Foo Foo4509.foo
