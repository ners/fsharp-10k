namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9720 = Foo of Foo9719 | Bar

[<RequireQualifiedAccess>]
module Foo9720 =
    let foo: Foo9720 = Foo9720.Foo Foo9719.foo
