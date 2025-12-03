namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo529 = Foo of Foo528 | Bar

[<RequireQualifiedAccess>]
module Foo529 =
    let foo: Foo529 = Foo529.Foo Foo528.foo
