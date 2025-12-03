namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9690 = Foo of Foo9689 | Bar

[<RequireQualifiedAccess>]
module Foo9690 =
    let foo: Foo9690 = Foo9690.Foo Foo9689.foo
