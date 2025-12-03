namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3056 = Foo of Foo3055 | Bar

[<RequireQualifiedAccess>]
module Foo3056 =
    let foo: Foo3056 = Foo3056.Foo Foo3055.foo
