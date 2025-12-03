namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3162 = Foo of Foo3161 | Bar

[<RequireQualifiedAccess>]
module Foo3162 =
    let foo: Foo3162 = Foo3162.Foo Foo3161.foo
