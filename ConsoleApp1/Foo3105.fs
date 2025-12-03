namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3105 = Foo of Foo3104 | Bar

[<RequireQualifiedAccess>]
module Foo3105 =
    let foo: Foo3105 = Foo3105.Foo Foo3104.foo
