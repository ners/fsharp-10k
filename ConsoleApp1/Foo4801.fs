namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4801 = Foo of Foo4800 | Bar

[<RequireQualifiedAccess>]
module Foo4801 =
    let foo: Foo4801 = Foo4801.Foo Foo4800.foo
