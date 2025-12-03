namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2734 = Foo of Foo2733 | Bar

[<RequireQualifiedAccess>]
module Foo2734 =
    let foo: Foo2734 = Foo2734.Foo Foo2733.foo
