namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2838 = Foo of Foo2837 | Bar

[<RequireQualifiedAccess>]
module Foo2838 =
    let foo: Foo2838 = Foo2838.Foo Foo2837.foo
