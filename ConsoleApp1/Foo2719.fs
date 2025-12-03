namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2719 = Foo of Foo2718 | Bar

[<RequireQualifiedAccess>]
module Foo2719 =
    let foo: Foo2719 = Foo2719.Foo Foo2718.foo
