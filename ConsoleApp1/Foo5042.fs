namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5042 = Foo of Foo5041 | Bar

[<RequireQualifiedAccess>]
module Foo5042 =
    let foo: Foo5042 = Foo5042.Foo Foo5041.foo
