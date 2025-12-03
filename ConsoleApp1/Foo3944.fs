namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3944 = Foo of Foo3943 | Bar

[<RequireQualifiedAccess>]
module Foo3944 =
    let foo: Foo3944 = Foo3944.Foo Foo3943.foo
