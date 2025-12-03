namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1188 = Foo of Foo1187 | Bar

[<RequireQualifiedAccess>]
module Foo1188 =
    let foo: Foo1188 = Foo1188.Foo Foo1187.foo
