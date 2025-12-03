namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4715 = Foo of Foo4714 | Bar

[<RequireQualifiedAccess>]
module Foo4715 =
    let foo: Foo4715 = Foo4715.Foo Foo4714.foo
