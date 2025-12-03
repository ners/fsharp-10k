namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9057 = Foo of Foo9056 | Bar

[<RequireQualifiedAccess>]
module Foo9057 =
    let foo: Foo9057 = Foo9057.Foo Foo9056.foo
