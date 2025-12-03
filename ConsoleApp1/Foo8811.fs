namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8811 = Foo of Foo8810 | Bar

[<RequireQualifiedAccess>]
module Foo8811 =
    let foo: Foo8811 = Foo8811.Foo Foo8810.foo
