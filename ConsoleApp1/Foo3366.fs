namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3366 = Foo of Foo3365 | Bar

[<RequireQualifiedAccess>]
module Foo3366 =
    let foo: Foo3366 = Foo3366.Foo Foo3365.foo
