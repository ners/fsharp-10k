namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo646 = Foo of Foo645 | Bar

[<RequireQualifiedAccess>]
module Foo646 =
    let foo: Foo646 = Foo646.Foo Foo645.foo
