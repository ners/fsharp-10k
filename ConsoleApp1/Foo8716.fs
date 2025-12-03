namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8716 = Foo of Foo8715 | Bar

[<RequireQualifiedAccess>]
module Foo8716 =
    let foo: Foo8716 = Foo8716.Foo Foo8715.foo
