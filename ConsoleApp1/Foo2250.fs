namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2250 = Foo of Foo2249 | Bar

[<RequireQualifiedAccess>]
module Foo2250 =
    let foo: Foo2250 = Foo2250.Foo Foo2249.foo
