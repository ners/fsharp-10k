namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo234 = Foo of Foo233 | Bar

[<RequireQualifiedAccess>]
module Foo234 =
    let foo: Foo234 = Foo234.Foo Foo233.foo
