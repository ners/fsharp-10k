namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5613 = Foo of Foo5612 | Bar

[<RequireQualifiedAccess>]
module Foo5613 =
    let foo: Foo5613 = Foo5613.Foo Foo5612.foo
