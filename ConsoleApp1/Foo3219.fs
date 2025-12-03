namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3219 = Foo of Foo3218 | Bar

[<RequireQualifiedAccess>]
module Foo3219 =
    let foo: Foo3219 = Foo3219.Foo Foo3218.foo
