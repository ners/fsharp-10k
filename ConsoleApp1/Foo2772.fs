namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2772 = Foo of Foo2771 | Bar

[<RequireQualifiedAccess>]
module Foo2772 =
    let foo: Foo2772 = Foo2772.Foo Foo2771.foo
