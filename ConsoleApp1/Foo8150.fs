namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8150 = Foo of Foo8149 | Bar

[<RequireQualifiedAccess>]
module Foo8150 =
    let foo: Foo8150 = Foo8150.Foo Foo8149.foo
