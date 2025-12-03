namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo759 = Foo of Foo758 | Bar

[<RequireQualifiedAccess>]
module Foo759 =
    let foo: Foo759 = Foo759.Foo Foo758.foo
