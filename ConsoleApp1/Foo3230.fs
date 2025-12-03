namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3230 = Foo of Foo3229 | Bar

[<RequireQualifiedAccess>]
module Foo3230 =
    let foo: Foo3230 = Foo3230.Foo Foo3229.foo
