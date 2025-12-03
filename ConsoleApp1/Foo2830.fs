namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2830 = Foo of Foo2829 | Bar

[<RequireQualifiedAccess>]
module Foo2830 =
    let foo: Foo2830 = Foo2830.Foo Foo2829.foo
