namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2339 = Foo of Foo2338 | Bar

[<RequireQualifiedAccess>]
module Foo2339 =
    let foo: Foo2339 = Foo2339.Foo Foo2338.foo
