namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1128 = Foo of Foo1127 | Bar

[<RequireQualifiedAccess>]
module Foo1128 =
    let foo: Foo1128 = Foo1128.Foo Foo1127.foo
