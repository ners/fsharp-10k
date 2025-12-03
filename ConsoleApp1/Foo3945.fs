namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3945 = Foo of Foo3944 | Bar

[<RequireQualifiedAccess>]
module Foo3945 =
    let foo: Foo3945 = Foo3945.Foo Foo3944.foo
