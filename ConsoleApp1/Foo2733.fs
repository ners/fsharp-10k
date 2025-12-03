namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2733 = Foo of Foo2732 | Bar

[<RequireQualifiedAccess>]
module Foo2733 =
    let foo: Foo2733 = Foo2733.Foo Foo2732.foo
