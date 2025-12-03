namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo966 = Foo of Foo965 | Bar

[<RequireQualifiedAccess>]
module Foo966 =
    let foo: Foo966 = Foo966.Foo Foo965.foo
