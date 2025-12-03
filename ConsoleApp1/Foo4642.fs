namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4642 = Foo of Foo4641 | Bar

[<RequireQualifiedAccess>]
module Foo4642 =
    let foo: Foo4642 = Foo4642.Foo Foo4641.foo
