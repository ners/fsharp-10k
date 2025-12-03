namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8057 = Foo of Foo8056 | Bar

[<RequireQualifiedAccess>]
module Foo8057 =
    let foo: Foo8057 = Foo8057.Foo Foo8056.foo
