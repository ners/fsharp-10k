namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1268 = Foo of Foo1267 | Bar

[<RequireQualifiedAccess>]
module Foo1268 =
    let foo: Foo1268 = Foo1268.Foo Foo1267.foo
