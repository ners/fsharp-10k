namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8677 = Foo of Foo8676 | Bar

[<RequireQualifiedAccess>]
module Foo8677 =
    let foo: Foo8677 = Foo8677.Foo Foo8676.foo
