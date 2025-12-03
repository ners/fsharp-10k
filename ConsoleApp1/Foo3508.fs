namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3508 = Foo of Foo3507 | Bar

[<RequireQualifiedAccess>]
module Foo3508 =
    let foo: Foo3508 = Foo3508.Foo Foo3507.foo
