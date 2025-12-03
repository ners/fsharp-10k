namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo829 = Foo of Foo828 | Bar

[<RequireQualifiedAccess>]
module Foo829 =
    let foo: Foo829 = Foo829.Foo Foo828.foo
