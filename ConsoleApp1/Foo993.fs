namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo993 = Foo of Foo992 | Bar

[<RequireQualifiedAccess>]
module Foo993 =
    let foo: Foo993 = Foo993.Foo Foo992.foo
