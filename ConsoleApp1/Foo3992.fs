namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3992 = Foo of Foo3991 | Bar

[<RequireQualifiedAccess>]
module Foo3992 =
    let foo: Foo3992 = Foo3992.Foo Foo3991.foo
