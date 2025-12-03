namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1196 = Foo of Foo1195 | Bar

[<RequireQualifiedAccess>]
module Foo1196 =
    let foo: Foo1196 = Foo1196.Foo Foo1195.foo
