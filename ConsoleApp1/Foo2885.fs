namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2885 = Foo of Foo2884 | Bar

[<RequireQualifiedAccess>]
module Foo2885 =
    let foo: Foo2885 = Foo2885.Foo Foo2884.foo
