namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3603 = Foo of Foo3602 | Bar

[<RequireQualifiedAccess>]
module Foo3603 =
    let foo: Foo3603 = Foo3603.Foo Foo3602.foo
