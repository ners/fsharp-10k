namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2887 = Foo of Foo2886 | Bar

[<RequireQualifiedAccess>]
module Foo2887 =
    let foo: Foo2887 = Foo2887.Foo Foo2886.foo
