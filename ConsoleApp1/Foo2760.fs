namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2760 = Foo of Foo2759 | Bar

[<RequireQualifiedAccess>]
module Foo2760 =
    let foo: Foo2760 = Foo2760.Foo Foo2759.foo
