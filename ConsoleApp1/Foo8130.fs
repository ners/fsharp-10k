namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8130 = Foo of Foo8129 | Bar

[<RequireQualifiedAccess>]
module Foo8130 =
    let foo: Foo8130 = Foo8130.Foo Foo8129.foo
