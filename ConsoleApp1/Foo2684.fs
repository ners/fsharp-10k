namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2684 = Foo of Foo2683 | Bar

[<RequireQualifiedAccess>]
module Foo2684 =
    let foo: Foo2684 = Foo2684.Foo Foo2683.foo
