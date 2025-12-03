namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9064 = Foo of Foo9063 | Bar

[<RequireQualifiedAccess>]
module Foo9064 =
    let foo: Foo9064 = Foo9064.Foo Foo9063.foo
