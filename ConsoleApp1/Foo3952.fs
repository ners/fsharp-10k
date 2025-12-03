namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3952 = Foo of Foo3951 | Bar

[<RequireQualifiedAccess>]
module Foo3952 =
    let foo: Foo3952 = Foo3952.Foo Foo3951.foo
