namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4030 = Foo of Foo4029 | Bar

[<RequireQualifiedAccess>]
module Foo4030 =
    let foo: Foo4030 = Foo4030.Foo Foo4029.foo
