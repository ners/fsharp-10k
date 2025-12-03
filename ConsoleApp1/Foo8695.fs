namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8695 = Foo of Foo8694 | Bar

[<RequireQualifiedAccess>]
module Foo8695 =
    let foo: Foo8695 = Foo8695.Foo Foo8694.foo
