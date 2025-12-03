namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8056 = Foo of Foo8055 | Bar

[<RequireQualifiedAccess>]
module Foo8056 =
    let foo: Foo8056 = Foo8056.Foo Foo8055.foo
