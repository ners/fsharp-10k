namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2595 = Foo of Foo2594 | Bar

[<RequireQualifiedAccess>]
module Foo2595 =
    let foo: Foo2595 = Foo2595.Foo Foo2594.foo
