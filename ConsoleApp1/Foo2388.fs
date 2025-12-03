namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2388 = Foo of Foo2387 | Bar

[<RequireQualifiedAccess>]
module Foo2388 =
    let foo: Foo2388 = Foo2388.Foo Foo2387.foo
