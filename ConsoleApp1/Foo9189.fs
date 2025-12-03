namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9189 = Foo of Foo9188 | Bar

[<RequireQualifiedAccess>]
module Foo9189 =
    let foo: Foo9189 = Foo9189.Foo Foo9188.foo
