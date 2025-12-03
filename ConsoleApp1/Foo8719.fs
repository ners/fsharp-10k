namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8719 = Foo of Foo8718 | Bar

[<RequireQualifiedAccess>]
module Foo8719 =
    let foo: Foo8719 = Foo8719.Foo Foo8718.foo
