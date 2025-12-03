namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo716 = Foo of Foo715 | Bar

[<RequireQualifiedAccess>]
module Foo716 =
    let foo: Foo716 = Foo716.Foo Foo715.foo
