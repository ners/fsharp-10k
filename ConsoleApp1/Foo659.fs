namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo659 = Foo of Foo658 | Bar

[<RequireQualifiedAccess>]
module Foo659 =
    let foo: Foo659 = Foo659.Foo Foo658.foo
