namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3866 = Foo of Foo3865 | Bar

[<RequireQualifiedAccess>]
module Foo3866 =
    let foo: Foo3866 = Foo3866.Foo Foo3865.foo
