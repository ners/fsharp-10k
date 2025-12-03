namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9830 = Foo of Foo9829 | Bar

[<RequireQualifiedAccess>]
module Foo9830 =
    let foo: Foo9830 = Foo9830.Foo Foo9829.foo
