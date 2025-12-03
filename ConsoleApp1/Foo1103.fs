namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1103 = Foo of Foo1102 | Bar

[<RequireQualifiedAccess>]
module Foo1103 =
    let foo: Foo1103 = Foo1103.Foo Foo1102.foo
