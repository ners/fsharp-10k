namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4952 = Foo of Foo4951 | Bar

[<RequireQualifiedAccess>]
module Foo4952 =
    let foo: Foo4952 = Foo4952.Foo Foo4951.foo
