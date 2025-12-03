namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9109 = Foo of Foo9108 | Bar

[<RequireQualifiedAccess>]
module Foo9109 =
    let foo: Foo9109 = Foo9109.Foo Foo9108.foo
