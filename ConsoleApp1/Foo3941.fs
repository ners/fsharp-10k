namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3941 = Foo of Foo3940 | Bar

[<RequireQualifiedAccess>]
module Foo3941 =
    let foo: Foo3941 = Foo3941.Foo Foo3940.foo
