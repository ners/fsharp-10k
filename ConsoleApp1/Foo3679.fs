namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3679 = Foo of Foo3678 | Bar

[<RequireQualifiedAccess>]
module Foo3679 =
    let foo: Foo3679 = Foo3679.Foo Foo3678.foo
