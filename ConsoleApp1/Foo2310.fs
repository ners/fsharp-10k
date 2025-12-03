namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2310 = Foo of Foo2309 | Bar

[<RequireQualifiedAccess>]
module Foo2310 =
    let foo: Foo2310 = Foo2310.Foo Foo2309.foo
