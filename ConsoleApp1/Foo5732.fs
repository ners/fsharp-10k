namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5732 = Foo of Foo5731 | Bar

[<RequireQualifiedAccess>]
module Foo5732 =
    let foo: Foo5732 = Foo5732.Foo Foo5731.foo
