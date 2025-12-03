namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5720 = Foo of Foo5719 | Bar

[<RequireQualifiedAccess>]
module Foo5720 =
    let foo: Foo5720 = Foo5720.Foo Foo5719.foo
