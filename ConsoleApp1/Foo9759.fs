namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9759 = Foo of Foo9758 | Bar

[<RequireQualifiedAccess>]
module Foo9759 =
    let foo: Foo9759 = Foo9759.Foo Foo9758.foo
