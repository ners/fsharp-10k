namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9043 = Foo of Foo9042 | Bar

[<RequireQualifiedAccess>]
module Foo9043 =
    let foo: Foo9043 = Foo9043.Foo Foo9042.foo
