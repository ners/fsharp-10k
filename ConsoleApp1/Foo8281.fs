namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8281 = Foo of Foo8280 | Bar

[<RequireQualifiedAccess>]
module Foo8281 =
    let foo: Foo8281 = Foo8281.Foo Foo8280.foo
