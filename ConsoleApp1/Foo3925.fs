namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3925 = Foo of Foo3924 | Bar

[<RequireQualifiedAccess>]
module Foo3925 =
    let foo: Foo3925 = Foo3925.Foo Foo3924.foo
