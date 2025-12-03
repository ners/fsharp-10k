namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo658 = Foo of Foo657 | Bar

[<RequireQualifiedAccess>]
module Foo658 =
    let foo: Foo658 = Foo658.Foo Foo657.foo
