namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6147 = Foo of Foo6146 | Bar

[<RequireQualifiedAccess>]
module Foo6147 =
    let foo: Foo6147 = Foo6147.Foo Foo6146.foo
