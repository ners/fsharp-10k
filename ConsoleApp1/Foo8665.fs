namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8665 = Foo of Foo8664 | Bar

[<RequireQualifiedAccess>]
module Foo8665 =
    let foo: Foo8665 = Foo8665.Foo Foo8664.foo
