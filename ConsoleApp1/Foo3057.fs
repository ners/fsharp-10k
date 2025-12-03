namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3057 = Foo of Foo3056 | Bar

[<RequireQualifiedAccess>]
module Foo3057 =
    let foo: Foo3057 = Foo3057.Foo Foo3056.foo
