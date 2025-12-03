namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1057 = Foo of Foo1056 | Bar

[<RequireQualifiedAccess>]
module Foo1057 =
    let foo: Foo1057 = Foo1057.Foo Foo1056.foo
