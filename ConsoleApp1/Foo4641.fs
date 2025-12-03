namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4641 = Foo of Foo4640 | Bar

[<RequireQualifiedAccess>]
module Foo4641 =
    let foo: Foo4641 = Foo4641.Foo Foo4640.foo
