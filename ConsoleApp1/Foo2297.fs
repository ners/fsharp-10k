namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2297 = Foo of Foo2296 | Bar

[<RequireQualifiedAccess>]
module Foo2297 =
    let foo: Foo2297 = Foo2297.Foo Foo2296.foo
