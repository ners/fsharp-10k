namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3912 = Foo of Foo3911 | Bar

[<RequireQualifiedAccess>]
module Foo3912 =
    let foo: Foo3912 = Foo3912.Foo Foo3911.foo
