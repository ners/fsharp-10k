namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2382 = Foo of Foo2381 | Bar

[<RequireQualifiedAccess>]
module Foo2382 =
    let foo: Foo2382 = Foo2382.Foo Foo2381.foo
