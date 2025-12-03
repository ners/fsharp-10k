namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5028 = Foo of Foo5027 | Bar

[<RequireQualifiedAccess>]
module Foo5028 =
    let foo: Foo5028 = Foo5028.Foo Foo5027.foo
