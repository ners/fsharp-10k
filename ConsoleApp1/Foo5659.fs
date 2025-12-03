namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5659 = Foo of Foo5658 | Bar

[<RequireQualifiedAccess>]
module Foo5659 =
    let foo: Foo5659 = Foo5659.Foo Foo5658.foo
