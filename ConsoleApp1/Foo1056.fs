namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1056 = Foo of Foo1055 | Bar

[<RequireQualifiedAccess>]
module Foo1056 =
    let foo: Foo1056 = Foo1056.Foo Foo1055.foo
