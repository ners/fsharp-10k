namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1102 = Foo of Foo1101 | Bar

[<RequireQualifiedAccess>]
module Foo1102 =
    let foo: Foo1102 = Foo1102.Foo Foo1101.foo
