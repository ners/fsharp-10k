namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo154 = Foo of Foo153 | Bar

[<RequireQualifiedAccess>]
module Foo154 =
    let foo: Foo154 = Foo154.Foo Foo153.foo
