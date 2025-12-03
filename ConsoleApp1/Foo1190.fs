namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1190 = Foo of Foo1189 | Bar

[<RequireQualifiedAccess>]
module Foo1190 =
    let foo: Foo1190 = Foo1190.Foo Foo1189.foo
