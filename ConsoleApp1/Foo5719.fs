namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5719 = Foo of Foo5718 | Bar

[<RequireQualifiedAccess>]
module Foo5719 =
    let foo: Foo5719 = Foo5719.Foo Foo5718.foo
