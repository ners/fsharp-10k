namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5594 = Foo of Foo5593 | Bar

[<RequireQualifiedAccess>]
module Foo5594 =
    let foo: Foo5594 = Foo5594.Foo Foo5593.foo
