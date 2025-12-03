namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4975 = Foo of Foo4974 | Bar

[<RequireQualifiedAccess>]
module Foo4975 =
    let foo: Foo4975 = Foo4975.Foo Foo4974.foo
