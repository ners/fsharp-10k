namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2834 = Foo of Foo2833 | Bar

[<RequireQualifiedAccess>]
module Foo2834 =
    let foo: Foo2834 = Foo2834.Foo Foo2833.foo
