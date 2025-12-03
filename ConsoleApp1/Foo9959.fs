namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9959 = Foo of Foo9958 | Bar

[<RequireQualifiedAccess>]
module Foo9959 =
    let foo: Foo9959 = Foo9959.Foo Foo9958.foo
