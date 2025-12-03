namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4663 = Foo of Foo4662 | Bar

[<RequireQualifiedAccess>]
module Foo4663 =
    let foo: Foo4663 = Foo4663.Foo Foo4662.foo
