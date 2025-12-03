namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3867 = Foo of Foo3866 | Bar

[<RequireQualifiedAccess>]
module Foo3867 =
    let foo: Foo3867 = Foo3867.Foo Foo3866.foo
