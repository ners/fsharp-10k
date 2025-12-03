namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3507 = Foo of Foo3506 | Bar

[<RequireQualifiedAccess>]
module Foo3507 =
    let foo: Foo3507 = Foo3507.Foo Foo3506.foo
