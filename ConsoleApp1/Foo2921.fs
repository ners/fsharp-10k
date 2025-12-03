namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2921 = Foo of Foo2920 | Bar

[<RequireQualifiedAccess>]
module Foo2921 =
    let foo: Foo2921 = Foo2921.Foo Foo2920.foo
