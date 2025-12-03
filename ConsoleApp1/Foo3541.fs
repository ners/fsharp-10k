namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3541 = Foo of Foo3540 | Bar

[<RequireQualifiedAccess>]
module Foo3541 =
    let foo: Foo3541 = Foo3541.Foo Foo3540.foo
