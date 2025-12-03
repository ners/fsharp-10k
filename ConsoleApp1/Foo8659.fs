namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8659 = Foo of Foo8658 | Bar

[<RequireQualifiedAccess>]
module Foo8659 =
    let foo: Foo8659 = Foo8659.Foo Foo8658.foo
