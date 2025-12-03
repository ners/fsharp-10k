namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9065 = Foo of Foo9064 | Bar

[<RequireQualifiedAccess>]
module Foo9065 =
    let foo: Foo9065 = Foo9065.Foo Foo9064.foo
