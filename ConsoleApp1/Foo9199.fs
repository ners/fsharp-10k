namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9199 = Foo of Foo9198 | Bar

[<RequireQualifiedAccess>]
module Foo9199 =
    let foo: Foo9199 = Foo9199.Foo Foo9198.foo
