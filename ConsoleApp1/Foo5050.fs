namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5050 = Foo of Foo5049 | Bar

[<RequireQualifiedAccess>]
module Foo5050 =
    let foo: Foo5050 = Foo5050.Foo Foo5049.foo
