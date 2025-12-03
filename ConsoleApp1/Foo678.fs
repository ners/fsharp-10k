namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo678 = Foo of Foo677 | Bar

[<RequireQualifiedAccess>]
module Foo678 =
    let foo: Foo678 = Foo678.Foo Foo677.foo
