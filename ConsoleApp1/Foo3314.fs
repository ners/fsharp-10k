namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3314 = Foo of Foo3313 | Bar

[<RequireQualifiedAccess>]
module Foo3314 =
    let foo: Foo3314 = Foo3314.Foo Foo3313.foo
