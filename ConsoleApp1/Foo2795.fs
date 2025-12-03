namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2795 = Foo of Foo2794 | Bar

[<RequireQualifiedAccess>]
module Foo2795 =
    let foo: Foo2795 = Foo2795.Foo Foo2794.foo
