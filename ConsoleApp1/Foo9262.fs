namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9262 = Foo of Foo9261 | Bar

[<RequireQualifiedAccess>]
module Foo9262 =
    let foo: Foo9262 = Foo9262.Foo Foo9261.foo
