namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1269 = Foo of Foo1268 | Bar

[<RequireQualifiedAccess>]
module Foo1269 =
    let foo: Foo1269 = Foo1269.Foo Foo1268.foo
