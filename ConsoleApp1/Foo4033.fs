namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4033 = Foo of Foo4032 | Bar

[<RequireQualifiedAccess>]
module Foo4033 =
    let foo: Foo4033 = Foo4033.Foo Foo4032.foo
