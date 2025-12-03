namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo510 = Foo of Foo509 | Bar

[<RequireQualifiedAccess>]
module Foo510 =
    let foo: Foo510 = Foo510.Foo Foo509.foo
