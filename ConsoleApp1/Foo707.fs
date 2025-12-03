namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo707 = Foo of Foo706 | Bar

[<RequireQualifiedAccess>]
module Foo707 =
    let foo: Foo707 = Foo707.Foo Foo706.foo
