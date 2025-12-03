namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3437 = Foo of Foo3436 | Bar

[<RequireQualifiedAccess>]
module Foo3437 =
    let foo: Foo3437 = Foo3437.Foo Foo3436.foo
