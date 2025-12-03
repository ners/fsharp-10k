namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2168 = Foo of Foo2167 | Bar

[<RequireQualifiedAccess>]
module Foo2168 =
    let foo: Foo2168 = Foo2168.Foo Foo2167.foo
