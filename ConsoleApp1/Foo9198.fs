namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9198 = Foo of Foo9197 | Bar

[<RequireQualifiedAccess>]
module Foo9198 =
    let foo: Foo9198 = Foo9198.Foo Foo9197.foo
