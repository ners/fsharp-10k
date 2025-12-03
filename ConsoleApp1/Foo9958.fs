namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9958 = Foo of Foo9957 | Bar

[<RequireQualifiedAccess>]
module Foo9958 =
    let foo: Foo9958 = Foo9958.Foo Foo9957.foo
