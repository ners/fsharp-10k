namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3815 = Foo of Foo3814 | Bar

[<RequireQualifiedAccess>]
module Foo3815 =
    let foo: Foo3815 = Foo3815.Foo Foo3814.foo
