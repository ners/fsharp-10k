namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3649 = Foo of Foo3648 | Bar

[<RequireQualifiedAccess>]
module Foo3649 =
    let foo: Foo3649 = Foo3649.Foo Foo3648.foo
