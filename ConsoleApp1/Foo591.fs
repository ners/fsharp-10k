namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo591 = Foo of Foo590 | Bar

[<RequireQualifiedAccess>]
module Foo591 =
    let foo: Foo591 = Foo591.Foo Foo590.foo
