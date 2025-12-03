namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9030 = Foo of Foo9029 | Bar

[<RequireQualifiedAccess>]
module Foo9030 =
    let foo: Foo9030 = Foo9030.Foo Foo9029.foo
