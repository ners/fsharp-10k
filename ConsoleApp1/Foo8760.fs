namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8760 = Foo of Foo8759 | Bar

[<RequireQualifiedAccess>]
module Foo8760 =
    let foo: Foo8760 = Foo8760.Foo Foo8759.foo
