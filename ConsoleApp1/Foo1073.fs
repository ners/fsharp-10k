namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1073 = Foo of Foo1072 | Bar

[<RequireQualifiedAccess>]
module Foo1073 =
    let foo: Foo1073 = Foo1073.Foo Foo1072.foo
