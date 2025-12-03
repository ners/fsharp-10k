namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4739 = Foo of Foo4738 | Bar

[<RequireQualifiedAccess>]
module Foo4739 =
    let foo: Foo4739 = Foo4739.Foo Foo4738.foo
