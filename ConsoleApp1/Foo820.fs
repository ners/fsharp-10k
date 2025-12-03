namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo820 = Foo of Foo819 | Bar

[<RequireQualifiedAccess>]
module Foo820 =
    let foo: Foo820 = Foo820.Foo Foo819.foo
