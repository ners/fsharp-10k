namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3257 = Foo of Foo3256 | Bar

[<RequireQualifiedAccess>]
module Foo3257 =
    let foo: Foo3257 = Foo3257.Foo Foo3256.foo
