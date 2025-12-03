namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3111 = Foo of Foo3110 | Bar

[<RequireQualifiedAccess>]
module Foo3111 =
    let foo: Foo3111 = Foo3111.Foo Foo3110.foo
