namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8664 = Foo of Foo8663 | Bar

[<RequireQualifiedAccess>]
module Foo8664 =
    let foo: Foo8664 = Foo8664.Foo Foo8663.foo
