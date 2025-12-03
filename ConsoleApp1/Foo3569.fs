namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3569 = Foo of Foo3568 | Bar

[<RequireQualifiedAccess>]
module Foo3569 =
    let foo: Foo3569 = Foo3569.Foo Foo3568.foo
