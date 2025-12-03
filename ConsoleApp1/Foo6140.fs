namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6140 = Foo of Foo6139 | Bar

[<RequireQualifiedAccess>]
module Foo6140 =
    let foo: Foo6140 = Foo6140.Foo Foo6139.foo
