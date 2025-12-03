namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2839 = Foo of Foo2838 | Bar

[<RequireQualifiedAccess>]
module Foo2839 =
    let foo: Foo2839 = Foo2839.Foo Foo2838.foo
