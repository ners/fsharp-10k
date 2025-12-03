namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3407 = Foo of Foo3406 | Bar

[<RequireQualifiedAccess>]
module Foo3407 =
    let foo: Foo3407 = Foo3407.Foo Foo3406.foo
