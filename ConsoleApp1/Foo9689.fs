namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9689 = Foo of Foo9688 | Bar

[<RequireQualifiedAccess>]
module Foo9689 =
    let foo: Foo9689 = Foo9689.Foo Foo9688.foo
