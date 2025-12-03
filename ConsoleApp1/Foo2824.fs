namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2824 = Foo of Foo2823 | Bar

[<RequireQualifiedAccess>]
module Foo2824 =
    let foo: Foo2824 = Foo2824.Foo Foo2823.foo
