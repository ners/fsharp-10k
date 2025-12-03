namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4028 = Foo of Foo4027 | Bar

[<RequireQualifiedAccess>]
module Foo4028 =
    let foo: Foo4028 = Foo4028.Foo Foo4027.foo
