namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2997 = Foo of Foo2996 | Bar

[<RequireQualifiedAccess>]
module Foo2997 =
    let foo: Foo2997 = Foo2997.Foo Foo2996.foo
