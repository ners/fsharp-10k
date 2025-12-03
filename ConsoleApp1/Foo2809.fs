namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2809 = Foo of Foo2808 | Bar

[<RequireQualifiedAccess>]
module Foo2809 =
    let foo: Foo2809 = Foo2809.Foo Foo2808.foo
