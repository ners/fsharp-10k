namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3028 = Foo of Foo3027 | Bar

[<RequireQualifiedAccess>]
module Foo3028 =
    let foo: Foo3028 = Foo3028.Foo Foo3027.foo
