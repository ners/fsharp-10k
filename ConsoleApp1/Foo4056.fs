namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4056 = Foo of Foo4055 | Bar

[<RequireQualifiedAccess>]
module Foo4056 =
    let foo: Foo4056 = Foo4056.Foo Foo4055.foo
