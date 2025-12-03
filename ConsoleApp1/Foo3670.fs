namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3670 = Foo of Foo3669 | Bar

[<RequireQualifiedAccess>]
module Foo3670 =
    let foo: Foo3670 = Foo3670.Foo Foo3669.foo
