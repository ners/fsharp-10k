namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2435 = Foo of Foo2434 | Bar

[<RequireQualifiedAccess>]
module Foo2435 =
    let foo: Foo2435 = Foo2435.Foo Foo2434.foo
