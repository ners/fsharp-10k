namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3015 = Foo of Foo3014 | Bar

[<RequireQualifiedAccess>]
module Foo3015 =
    let foo: Foo3015 = Foo3015.Foo Foo3014.foo
