namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8613 = Foo of Foo8612 | Bar

[<RequireQualifiedAccess>]
module Foo8613 =
    let foo: Foo8613 = Foo8613.Foo Foo8612.foo
