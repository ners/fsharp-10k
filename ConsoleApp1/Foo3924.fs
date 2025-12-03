namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3924 = Foo of Foo3923 | Bar

[<RequireQualifiedAccess>]
module Foo3924 =
    let foo: Foo3924 = Foo3924.Foo Foo3923.foo
