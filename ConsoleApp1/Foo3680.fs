namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3680 = Foo of Foo3679 | Bar

[<RequireQualifiedAccess>]
module Foo3680 =
    let foo: Foo3680 = Foo3680.Foo Foo3679.foo
