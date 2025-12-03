namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1191 = Foo of Foo1190 | Bar

[<RequireQualifiedAccess>]
module Foo1191 =
    let foo: Foo1191 = Foo1191.Foo Foo1190.foo
