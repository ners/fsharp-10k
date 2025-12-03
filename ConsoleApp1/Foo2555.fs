namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2555 = Foo of Foo2554 | Bar

[<RequireQualifiedAccess>]
module Foo2555 =
    let foo: Foo2555 = Foo2555.Foo Foo2554.foo
