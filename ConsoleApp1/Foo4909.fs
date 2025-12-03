namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4909 = Foo of Foo4908 | Bar

[<RequireQualifiedAccess>]
module Foo4909 =
    let foo: Foo4909 = Foo4909.Foo Foo4908.foo
