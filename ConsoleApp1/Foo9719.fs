namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9719 = Foo of Foo9718 | Bar

[<RequireQualifiedAccess>]
module Foo9719 =
    let foo: Foo9719 = Foo9719.Foo Foo9718.foo
