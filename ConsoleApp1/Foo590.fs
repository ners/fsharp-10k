namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo590 = Foo of Foo589 | Bar

[<RequireQualifiedAccess>]
module Foo590 =
    let foo: Foo590 = Foo590.Foo Foo589.foo
