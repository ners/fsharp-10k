namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4360 = Foo of Foo4359 | Bar

[<RequireQualifiedAccess>]
module Foo4360 =
    let foo: Foo4360 = Foo4360.Foo Foo4359.foo
