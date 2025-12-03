namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9236 = Foo of Foo9235 | Bar

[<RequireQualifiedAccess>]
module Foo9236 =
    let foo: Foo9236 = Foo9236.Foo Foo9235.foo
