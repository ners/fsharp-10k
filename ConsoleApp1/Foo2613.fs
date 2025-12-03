namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2613 = Foo of Foo2612 | Bar

[<RequireQualifiedAccess>]
module Foo2613 =
    let foo: Foo2613 = Foo2613.Foo Foo2612.foo
