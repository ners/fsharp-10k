namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo638 = Foo of Foo637 | Bar

[<RequireQualifiedAccess>]
module Foo638 =
    let foo: Foo638 = Foo638.Foo Foo637.foo
