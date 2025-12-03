namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4996 = Foo of Foo4995 | Bar

[<RequireQualifiedAccess>]
module Foo4996 =
    let foo: Foo4996 = Foo4996.Foo Foo4995.foo
